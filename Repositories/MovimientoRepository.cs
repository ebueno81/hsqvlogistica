using HsqvLogistica.Data;
using HsqvLogistica.Models.DTOs.Movimientos;
using HsqvLogistica.Models.Entities.Store;
using HsqvLogistica.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace HsqvLogistica.Repositories
{
    public class MovimientoRepository : IMovimientoRepository
    {
        private readonly IDbContextFactory<StoreDbContext> _contextFactory;

        public MovimientoRepository(
            IDbContextFactory<StoreDbContext> contextFactory)
        {
            _contextFactory = contextFactory;
        }

        // ==========================================
        // LISTADO DE MOVIMIENTOS - KARDEX
        // ==========================================

        public async Task<MovimientoPagedResultDto> SearchAsync(
            MovimientoFilterDto filter,
            CancellationToken cancellationToken)
        {
            await using var context =
                await _contextFactory.CreateDbContextAsync(cancellationToken);

            var query = context.Movimientos
                .AsNoTracking()
                .AsQueryable();

            // ==========================================
            // 1. FILTROS
            // ==========================================

            if (!string.IsNullOrEmpty(filter.Tipo))
            {
                query = query.Where(x =>
                    x.IdMotivoNavigation!.TipoMov == filter.Tipo);
            }

            if (!string.IsNullOrEmpty(filter.Cliente))
            {
                query = query.Where(x =>
                    x.Cliente != null &&
                    x.Cliente.Contains(filter.Cliente));
            }

            if (filter.FechaDesde.HasValue)
            {
                query = query.Where(x =>
                    x.Fecha >= filter.FechaDesde);
            }

            if (filter.FechaHasta.HasValue)
            {
                query = query.Where(x =>
                    x.Fecha <= filter.FechaHasta);
            }

            // ==========================================
            // 2. TOTAL DE REGISTROS
            // ==========================================

            var total = await query.CountAsync(cancellationToken);

            // ==========================================
            // 3. PAGINACIÓN
            // ==========================================

            int page = Math.Max(0, filter.Page);
            int pageSize = filter.PageSize > 0
                ? filter.PageSize
                : 10;

            int skip = page * pageSize;

            // ==========================================
            // 4. CONSULTAR MOVIMIENTOS Y FACTURAS
            // ==========================================

            var items = await query
                .OrderByDescending(x => x.Id)
                .Skip(skip)
                .Take(pageSize)
                .Select(x => new MovimientoDto
                {
                    // Datos existentes
                    Id = x.Id,
                    IdPedido = x.IdPedido,
                    IdMotivo = x.IdMotivo ?? 0,
                    Cliente = x.Cliente,
                    Fecha = (DateOnly)x.Fecha,
                    SerieGuia = x.SerieGuia,
                    NroGuia = x.NroGuia,
                    Activo = x.Activo,
                    Motivo = x.IdMotivoNavigation!.Descripcion,
                    Tipo = x.IdMotivoNavigation!.TipoMov,

                    // Costo del servicio
                    CostoServicio = x.CostoServicio,
                    Moneda = x.Moneda,
                    EstadoFacturacion = x.EstadoFacturacion,

                    // ======================================
                    // FACTURA RELACIONADA
                    // ======================================

                    IdFactura = context.FacturaServicioDetalles
                        .Where(d =>
                            d.CodOperacion == "KAR" &&
                            d.IdOperacion == x.Id &&
                            d.Activo &&
                            d.IdFacturaNavigation.Estado == "R")
                        .OrderByDescending(d => d.IdFactura)
                        .Select(d => (int?)d.IdFactura)
                        .FirstOrDefault(),

                    NroFactura = context.FacturaServicioDetalles
                        .Where(d =>
                            d.CodOperacion == "KAR" &&
                            d.IdOperacion == x.Id &&
                            d.Activo &&
                            d.IdFacturaNavigation.Estado == "R")
                        .OrderByDescending(d => d.IdFactura)
                        .Select(d => d.IdFacturaNavigation.NroFactura)
                        .FirstOrDefault()
                })
                .ToListAsync(cancellationToken);

            // ==========================================
            // 5. RETORNAR RESULTADOS
            // ==========================================

            return new MovimientoPagedResultDto
            {
                Items = items,
                TotalItems = total
            };
        }

        // ==========================================
        // REGISTRAR MOVIMIENTO Y ACTUALIZAR STOCK
        // ==========================================


        public async Task<int> CreateAsync(Movimiento movimiento)
        {
            await using var context =
                await _contextFactory.CreateDbContextAsync();

            await using var transaction =
                await context.Database.BeginTransactionAsync();

            try
            {
                // 1. Registrar cabecera y detalles.
                context.Movimientos.Add(movimiento);

                await context.SaveChangesAsync();

                // 2. Actualizar stock.
                await ActualizarStockAsync(
                    context,
                    movimiento.Id,
                    1);

                // 3. Recalcular devoluciones si corresponde.
                if (movimiento.IdPedido.HasValue &&
                    movimiento.IdPedido.Value > 0 &&
                    movimiento.IdMotivo == 2)
                {
                    await context.Database.ExecuteSqlInterpolatedAsync($@"
                EXEC dbo.usp_RecalcularDevolucionesPedido
                    @IdPedido = {movimiento.IdPedido.Value},
                    @UsuarioModifica = {movimiento.UsuaCreacion}");
                }

                // 4. Confirmar todo.
                await transaction.CommitAsync();

                return movimiento.Id;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        // ==========================================
        // OBTENER MOVIMIENTO POR ID
        // ==========================================
        public async Task<Movimiento?> GetByIdAsync(int id)
        {
            await using var context =
                await _contextFactory.CreateDbContextAsync();

            return await context.Movimientos
                .AsNoTracking()
                .Include(m => m.IdMotivoNavigation)
                .Include(m => m.MovimientoDetalles)
                    .ThenInclude(d => d.IdArticuloNavigation)
                .FirstOrDefaultAsync(m => m.Id == id);
        }

        // ==========================================
        // ANULAR MOVIMIENTO Y REVERTIR STOCK
        // ==========================================

        public async Task<bool> AnularMovimiento(
            int id,
            string usuarioModifica)
        {
            await using var context =
                await _contextFactory.CreateDbContextAsync();

            await using var transaction =
                await context.Database.BeginTransactionAsync();

            try
            {
                // ==========================================
                // 1. OBTENER MOVIMIENTO
                // ==========================================

                var movimiento = await context.Movimientos
                    .AsNoTracking()
                    .FirstOrDefaultAsync(x => x.Id == id);

                if (movimiento == null)
                {
                    throw new InvalidOperationException(
                        "El movimiento no existe.");
                }

                if (movimiento.Activo != true)
                {
                    throw new InvalidOperationException(
                        "El movimiento ya se encuentra anulado.");
                }

                // ==========================================
                // 2. IDENTIFICAR MOVIMIENTO CON PEDIDO
                // ==========================================

                bool tienePedido =
                    movimiento.IdPedido.HasValue &&
                    movimiento.IdPedido.Value > 0;

                bool esDevolucion =
                    tienePedido &&
                    movimiento.IdMotivo == 2;

                bool esSalidaPedido =
                    tienePedido &&
                    movimiento.IdMotivo == 1;

                // ==========================================
                // 3. VALIDAR SALIDA CON DEVOLUCIONES
                // ==========================================

                if (esSalidaPedido)
                {
                    int idPedido = movimiento.IdPedido!.Value;

                    bool tieneDevoluciones = await context.Movimientos
                        .AsNoTracking()
                        .AnyAsync(x =>
                            x.IdPedido == idPedido &&
                            x.IdMotivo == 2 &&
                            x.Activo == true);

                    if (tieneDevoluciones)
                    {
                        throw new InvalidOperationException(
                            "No se puede anular la salida porque " +
                            "el pedido tiene devoluciones activas. " +
                            "Primero debe anular las devoluciones.");
                    }
                }

                // ==========================================
                // 4. ANULAR MOVIMIENTO Y DETALLES
                // ==========================================

                await context.Database.ExecuteSqlInterpolatedAsync($@"
            EXEC dbo.sp_ActualizarAnularMovimiento
                @Id = {id},
                @Usuario_Modifica = {usuarioModifica}");

                // ==========================================
                // 5. REVERTIR STOCK
                // ==========================================

                await ActualizarStockAsync(
                    context,
                    id,
                    -1);

                // ==========================================
                // 6. RECALCULAR DEVOLUCIONES DEL PEDIDO
                // ==========================================

                if (esDevolucion)
                {
                    int idPedido = movimiento.IdPedido!.Value;

                    await context.Database.ExecuteSqlInterpolatedAsync($@"
                EXEC dbo.usp_RecalcularDevolucionesPedido
                    @IdPedido = {idPedido},
                    @UsuarioModifica = {usuarioModifica}");
                }

                // ==========================================
                // 7. CONFIRMAR TRANSACCION
                // ==========================================

                await transaction.CommitAsync();

                return true;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }


        // ==========================================
        // ACTUALIZAR STOCK
        // ==========================================
        private static async Task ActualizarStockAsync(
            StoreDbContext context,
            int idMovimiento,
            int factor)
        {
            await context.Database.ExecuteSqlInterpolatedAsync($@"
                EXEC usp_ActualizarStockArticulo
                    @IdMovimiento = {idMovimiento},
                    @Factor = {factor}");
        }



        public async Task<bool> UpdateDatosAdministrativosAsync(
            MovimientoEditarDto dto,
            string usuarioModifica)
        {
            await using var context =
                await _contextFactory.CreateDbContextAsync();

            await using var transaction =
                await context.Database.BeginTransactionAsync(
                    System.Data.IsolationLevel.Serializable);

            try
            {
                // ==========================================
                // 1. VALIDACIONES ADMINISTRATIVAS
                // ==========================================

                if (string.IsNullOrWhiteSpace(usuarioModifica))
                    throw new InvalidOperationException(
                        "No se identificó al usuario.");

                var serie = dto.SerieGuia?.Trim().ToUpperInvariant();
                var numero = dto.NroGuia?.Trim().ToUpperInvariant();
                var observacion = dto.Observacion?.Trim();

                if (string.IsNullOrWhiteSpace(serie) ||
                    serie.Length < 4 ||
                    serie.Length > 5)
                {
                    throw new InvalidOperationException(
                        "La serie de guía debe contener entre 4 y 5 caracteres.");
                }

                if (string.IsNullOrWhiteSpace(numero) ||
                    numero.Length > 10)
                {
                    throw new InvalidOperationException(
                        "El número de guía debe contener entre 1 y 10 caracteres.");
                }

                if (observacion?.Length > 500)
                {
                    throw new InvalidOperationException(
                        "La observación no puede superar los 500 caracteres.");
                }

                if (usuarioModifica.Length > 10)
                {
                    throw new InvalidOperationException(
                        "El código de usuario supera los 10 caracteres.");
                }

                // ==========================================
                // 2. VALIDAR COSTO Y MONEDA
                // ==========================================

                if (dto.CostoServicio.HasValue &&
                    dto.CostoServicio.Value < 0)
                {
                    throw new InvalidOperationException(
                        "El costo del servicio no puede ser negativo.");
                }

                var moneda = dto.Moneda?.Trim().ToUpperInvariant();

                if (moneda != "MN" && moneda != "US")
                {
                    throw new InvalidOperationException(
                        "La moneda debe ser MN o US.");
                }

                // ==========================================
                // 3. BUSCAR MOVIMIENTO ACTIVO
                // ==========================================

                var movimiento = await context.Movimientos
                    .FirstOrDefaultAsync(x =>
                        x.Id == dto.Id &&
                        x.Activo == true);

                if (movimiento == null)
                {
                    throw new InvalidOperationException(
                        "El movimiento no existe o está anulado.");
                }

                // ==========================================
                // 4. VALIDAR SI YA ESTÁ FACTURADO
                // ==========================================

                bool estaFacturado = await context.FacturaServicioDetalles
                    .AsNoTracking()
                    .AnyAsync(d =>
                        d.Activo &&
                        d.CodOperacion == "KAR" &&
                        d.IdOperacion == movimiento.Id &&
                        d.IdFacturaNavigation.Estado == "R");

                bool cambioComercial =
                    movimiento.CostoServicio != dto.CostoServicio ||
                    (movimiento.Moneda ?? "MN").Trim() != moneda;

                if (estaFacturado && cambioComercial)
                {
                    throw new InvalidOperationException(
                        "No se puede modificar el costo ni la moneda " +
                        "de un movimiento que ya está facturado.");
                }

                // ==========================================
                // 5. ACTUALIZAR DATOS ADMINISTRATIVOS
                // ==========================================

                movimiento.SerieGuia = serie;
                movimiento.NroGuia = numero;
                movimiento.Detalles = observacion;

                // ==========================================
                // 6. ACTUALIZAR COSTO Y MONEDA
                // ==========================================

                if (!estaFacturado)
                {
                    movimiento.CostoServicio = dto.CostoServicio;
                    movimiento.Moneda = moneda;
                }

                // ==========================================
                // 7. AUDITORÍA
                // ==========================================

                movimiento.UsuaModifica = usuarioModifica;
                movimiento.FechaModifica = DateTime.Now;

                // No actualizar MovimientoDetalle.
                // No modificar IdPedido ni IdMotivo.
                // No ejecutar procedimientos de stock.

                await context.SaveChangesAsync();

                await transaction.CommitAsync();

                return true;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<bool> EstaFacturadoAsync(int idMovimiento)
        {
            await using var context =
                await _contextFactory.CreateDbContextAsync();

            return await context.FacturaServicioDetalles
                .AsNoTracking()
                .AnyAsync(d =>
                    d.Activo &&
                    d.CodOperacion == "KAR" &&
                    d.IdOperacion == idMovimiento &&
                    d.IdFacturaNavigation.Estado == "R");
        }

    }
}
