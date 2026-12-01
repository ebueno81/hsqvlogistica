
using HsqvLogistica.Data;
using HsqvLogistica.Models.DTOs.Facturacion;
using HsqvLogistica.Models.Entities.Store;
using HsqvLogistica.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace HsqvLogistica.Repositories;

public class FacturaServicioRepository : IFacturaServicioRepository
{
    private readonly IDbContextFactory<StoreDbContext> _contextFactory;

    public FacturaServicioRepository(
        IDbContextFactory<StoreDbContext> contextFactory)
    {
        _contextFactory = contextFactory;
    }

    // ==========================================
    // REGISTRAR FACTURA
    // ==========================================
    public async Task<int> CreateAsync(
        FacturaServicioGuardarDto dto,
        string usuario)
    {
        await using var context =
            await _contextFactory.CreateDbContextAsync();

        await using var transaction =
            await context.Database.BeginTransactionAsync(
                System.Data.IsolationLevel.Serializable);

        ValidarCabecera(dto, usuario);

        var detalles = NormalizarDetalles(dto.Detalles);

        await ValidarOperacionesAsync(
            context, detalles, dto.Moneda);

        var factura = new FacturaServicio
        {
            NroFactura = dto.NroFactura.Trim(),
            FechaFactura = dto.FechaFactura,
            Moneda = dto.Moneda,
            ImporteTotal = detalles.Sum(x => x.ImporteServicio),
            Estado = "R",
            Observaciones = dto.Observaciones?.Trim(),
            UsuaCreacion = usuario,
            FechaCreacion = DateTime.Now,
            FacturaServicioDetalles = detalles.Select(d =>
                new FacturaServicioDetalle
                {
                    CodOperacion = d.CodOperacion,
                    IdOperacion = d.IdOperacion,
                    ImporteServicio = d.ImporteServicio,
                    Activo = true
                }).ToList()
        };

        await context.FacturaServicios.AddAsync(factura);
        await context.SaveChangesAsync();

        await transaction.CommitAsync();

        return factura.Id;
    }

    // ==========================================
    // BUSCAR FACTURA POR ID
    // ==========================================
    public async Task<FacturaServicioDto?> GetByIdAsync(int id)
    {
        await using var context =
            await _contextFactory.CreateDbContextAsync();

        var factura = await context.FacturaServicios
            .AsNoTracking()
            .Include(x => x.FacturaServicioDetalles)
            .FirstOrDefaultAsync(x => x.Id == id);

        return factura == null
            ? null
            : MapearFactura(factura);
    }

    // ==========================================
    // LISTADO Y FILTROS
    // ==========================================
    public async Task<FacturaServicioPagedResultDto> SearchAsync(
        FacturaServicioFilterDto filter,
        CancellationToken cancellationToken = default)
    {
        await using var context =
            await _contextFactory.CreateDbContextAsync(
                cancellationToken);

        var query = context.FacturaServicios
            .AsNoTracking()
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(filter.NroFactura))
        {
            var numero = filter.NroFactura.Trim();

            query = query.Where(x =>
                x.NroFactura.Contains(numero));
        }

        if (filter.FechaDesde.HasValue)
        {
            query = query.Where(x =>
                x.FechaFactura >= filter.FechaDesde.Value);
        }

        if (filter.FechaHasta.HasValue)
        {
            query = query.Where(x =>
                x.FechaFactura <= filter.FechaHasta.Value);
        }


        if (!string.IsNullOrWhiteSpace(filter.Estado))
        {
            switch (filter.Estado.Trim().ToUpperInvariant())
            {
                case "R":
                    // Facturas registradas
                    query = query.Where(x =>
                        x.Estado == "R");
                    break;

                case "A":
                    // Facturas anuladas
                    query = query.Where(x =>
                        x.Estado == "A");
                    break;

                case "C":
                    // Facturas registradas y pagadas
                    query = query.Where(x =>
                        x.Estado == "R" &&
                        x.EstadoPago == "C");
                    break;

                case "P":
                    // Facturas registradas y pendientes
                    // Nunca incluir facturas anuladas
                    query = query.Where(x =>
                        x.Estado == "R" &&
                        x.EstadoPago == "P");
                    break;

                case "TOD":
                    // Todas las facturas
                    break;
            }
        }


        var total = await query.CountAsync(cancellationToken);

        var page = Math.Max(0, filter.Page);

        var pageSize = Math.Clamp(filter.PageSize, 1, 100);

        var facturas = await query
            .OrderByDescending(x => x.Id)
            .Skip(page * pageSize)
            .Take(pageSize)
            .Include(x => x.FacturaServicioDetalles)
            .ToListAsync(cancellationToken);

        return new FacturaServicioPagedResultDto
        {
            Items = facturas.Select(MapearFactura).ToList(),
            TotalItems = total
        };
    }

    // ==========================================
    // EDITAR FACTURA
    // ==========================================
    public async Task<bool> UpdateAsync(
        FacturaServicioGuardarDto dto,
        string usuario)
    {
        await using var context =
            await _contextFactory.CreateDbContextAsync();

        await using var transaction =
            await context.Database.BeginTransactionAsync(
                System.Data.IsolationLevel.Serializable);

        ValidarCabecera(dto, usuario);

        var factura = await context.FacturaServicios
            .Include(x => x.FacturaServicioDetalles)
            .FirstOrDefaultAsync(x => x.Id == dto.Id);

        if (factura == null)
            return false;

        if (factura.Estado != "R")
        {
            throw new InvalidOperationException(
                "Solo se pueden editar facturas registradas.");
        }

        var detalles = NormalizarDetalles(dto.Detalles);

        await ValidarOperacionesAsync(
            context, detalles, dto.Moneda, factura.Id);

        // Primero liberar las asociaciones anteriores.
        foreach (var detalle in factura.FacturaServicioDetalles
            .Where(x => x.Activo))
        {
            detalle.Activo = false;
        }

        // Guardamos este cambio dentro de la transacción
        // antes de insertar los nuevos detalles, para evitar
        // conflictos con el índice único filtrado.
        await context.SaveChangesAsync();

        factura.NroFactura = dto.NroFactura.Trim();
        factura.FechaFactura = dto.FechaFactura;
        factura.Moneda = dto.Moneda;
        factura.ImporteTotal = detalles.Sum(x => x.ImporteServicio);
        factura.Observaciones = dto.Observaciones?.Trim();
        factura.UsuaModifica = usuario;
        factura.FechaModifica = DateTime.Now;

        foreach (var detalle in detalles)
        {
            factura.FacturaServicioDetalles.Add(
                new FacturaServicioDetalle
                {
                    CodOperacion = detalle.CodOperacion,
                    IdOperacion = detalle.IdOperacion,
                    ImporteServicio = detalle.ImporteServicio,
                    Activo = true
                });
        }

        await context.SaveChangesAsync();

        await transaction.CommitAsync();

        return true;
    }

    // ==========================================
    // ANULAR FACTURA
    // ==========================================
    public async Task<bool> AnularAsync(
        int id,
        string usuario)
    {
        if (string.IsNullOrWhiteSpace(usuario))
        {
            throw new InvalidOperationException(
                "Debe identificar al usuario.");
        }

        if (usuario.Length > 100)
        {
            throw new InvalidOperationException(
                "El código de usuario es demasiado largo.");
        }

        await using var context =
            await _contextFactory.CreateDbContextAsync();

        await using var transaction =
            await context.Database.BeginTransactionAsync(
                System.Data.IsolationLevel.Serializable);

        var factura = await context.FacturaServicios
            .Include(x => x.FacturaServicioDetalles)
            .FirstOrDefaultAsync(x => x.Id == id);

        if (factura == null || factura.Estado != "R")
            return false;

        factura.Estado = "A";
        factura.UsuaModifica = usuario;
        factura.FechaModifica = DateTime.Now;

        // Los detalles quedan en historial, pero inactivos.
        foreach (var detalle in factura.FacturaServicioDetalles)
        {
            detalle.Activo = false;
        }

        await context.SaveChangesAsync();

        await transaction.CommitAsync();

        return true;
    }

    // ==========================================
    // VALIDACIONES DE CABECERA
    // ==========================================
    private static void ValidarCabecera(
        FacturaServicioGuardarDto dto,
        string usuario)
    {
        if (string.IsNullOrWhiteSpace(usuario) ||
            usuario.Length > 100)
        {
            throw new InvalidOperationException(
                "El usuario de registro no es válido.");
        }

        if (string.IsNullOrWhiteSpace(dto.NroFactura) ||
            dto.NroFactura.Trim().Length > 40)
        {
            throw new InvalidOperationException(
                "El número de factura es obligatorio y debe " +
                "tener como máximo 40 caracteres.");
        }

        if (dto.FechaFactura == default)
        {
            throw new InvalidOperationException(
                "Debe indicar la fecha de factura.");
        }

        if (dto.Moneda != "MN" && dto.Moneda != "US")
        {
            throw new InvalidOperationException(
                "La moneda debe ser MN o US.");
        }

        if (dto.Observaciones?.Length > 500)
        {
            throw new InvalidOperationException(
                "La observación supera los 500 caracteres.");
        }
    }

    // ==========================================
    // NORMALIZAR Y VALIDAR DETALLES
    // ==========================================
    private static List<FacturaServicioDetalleDto>
        NormalizarDetalles(
            List<FacturaServicioDetalleDto>? detalles)
    {
        if (detalles == null || detalles.Count == 0)
        {
            throw new InvalidOperationException(
                "Debe agregar al menos un servicio.");
        }

        var resultado = detalles.Select(d =>
            new FacturaServicioDetalleDto
            {
                CodOperacion = d.CodOperacion?
                    .Trim().ToUpperInvariant() ?? "",
                IdOperacion = d.IdOperacion,
                ImporteServicio = d.ImporteServicio
            }).ToList();

        foreach (var detalle in resultado)
        {
            if (detalle.CodOperacion != "GAR" &&
                detalle.CodOperacion != "KAR")
            {
                throw new InvalidOperationException(
                    "Tipo de operación no permitido.");
            }

            if (detalle.IdOperacion <= 0)
            {
                throw new InvalidOperationException(
                    "El identificador de operación es inválido.");
            }

            if (detalle.ImporteServicio <= 0)
            {
                throw new InvalidOperationException(
                    "El importe del servicio debe ser mayor a cero.");
            }
        }

        var repetidos = resultado
            .GroupBy(x => new
            {
                x.CodOperacion,
                x.IdOperacion
            })
            .Any(g => g.Count() > 1);

        if (repetidos)
        {
            throw new InvalidOperationException(
                "Existen servicios repetidos en la factura.");
        }

        return resultado;
    }

    // ==========================================
    // VALIDAR OPERACIONES DE ORIGEN
    // ==========================================
    private static async Task ValidarOperacionesAsync(
        StoreDbContext context,
        List<FacturaServicioDetalleDto> detalles,
        string monedaFactura,
        int? idFacturaExcluir = null)
    {
        var operaciones = detalles
            .Select(x => new { x.CodOperacion, x.IdOperacion })
            .ToList();

        // Comprobar asociaciones activas en otras facturas.
        var codigos = operaciones
            .Select(x => x.CodOperacion)
            .Distinct()
            .ToArray();

        var ids = operaciones
            .Select(x => x.IdOperacion)
            .Distinct()
            .ToArray();

        var existentes = await context.FacturaServicioDetalles
            .AsNoTracking()
            .Where(x =>
                x.Activo &&
                codigos.Contains(x.CodOperacion) &&
                ids.Contains(x.IdOperacion) &&
                x.IdFacturaNavigation.Estado == "R" &&
                (!idFacturaExcluir.HasValue ||
                 x.IdFactura != idFacturaExcluir.Value))
            .Select(x => new
            {
                x.CodOperacion,
                x.IdOperacion
            })
            .ToListAsync();

        if (existentes.Any(x => operaciones.Any(o =>
            o.CodOperacion == x.CodOperacion &&
            o.IdOperacion == x.IdOperacion)))
        {
            throw new InvalidOperationException(
                "Uno o más servicios ya están facturados.");
        }

        foreach (var detalle in detalles)
        {
            decimal? costoOrigen;
            string? monedaOrigen;

            if (detalle.CodOperacion == "GAR")
            {
                var garantia = await context.Garantia
                    .AsNoTracking()
                    .Where(x =>
                        x.Id == detalle.IdOperacion &&
                        x.Activo == true)
                    .Select(x => new
                    {
                        x.CostoServicio,
                        x.Moneda
                    })
                    .FirstOrDefaultAsync();

                if (garantia == null)
                    throw new InvalidOperationException(
                        $"La garantía {detalle.IdOperacion} " +
                        "no existe o está anulada.");

                costoOrigen = garantia.CostoServicio;
                monedaOrigen = garantia.Moneda;
            }
            else
            {
                var movimiento = await context.Movimientos
                    .AsNoTracking()
                    .Where(x =>
                        x.Id == detalle.IdOperacion &&
                        x.Activo == true)
                    .Select(x => new
                    {
                        x.CostoServicio,
                        x.Moneda
                    })
                    .FirstOrDefaultAsync();

                if (movimiento == null)
                    throw new InvalidOperationException(
                        $"El movimiento {detalle.IdOperacion} " +
                        "no existe o está anulado.");

                costoOrigen = movimiento.CostoServicio;
                monedaOrigen = movimiento.Moneda;
            }

            if (!costoOrigen.HasValue || costoOrigen <= 0)
            {
                throw new InvalidOperationException(
                    $"{detalle.CodOperacion}-{detalle.IdOperacion} " +
                    "no tiene un costo de servicio válido.");
            }

            if (monedaOrigen?.Trim().ToUpperInvariant() !=
                monedaFactura)
            {
                throw new InvalidOperationException(
                    $"{detalle.CodOperacion}-{detalle.IdOperacion} " +
                    "tiene una moneda diferente a la factura.");
            }

            if (detalle.ImporteServicio != costoOrigen.Value)
            {
                throw new InvalidOperationException(
                    $"El importe de {detalle.CodOperacion}-" +
                    $"{detalle.IdOperacion} debe ser " +
                    $"{costoOrigen.Value:N2}.");
            }
        }
    }

    // ==========================================
    // CONVERTIR ENTIDAD A DTO
    // ==========================================
    private static FacturaServicioDto MapearFactura(
        FacturaServicio factura)
    {
        return new FacturaServicioDto
        {
            Id = factura.Id,
            NroFactura = factura.NroFactura,
            FechaFactura = factura.FechaFactura,
            Moneda = factura.Moneda,
            ImporteTotal = factura.ImporteTotal,
            Estado = factura.Estado,
            EstadoPago = factura.EstadoPago?.Trim() ?? "P",
            Observaciones = factura.Observaciones,
            UsuaCreacion = factura.UsuaCreacion,
            FechaCreacion = factura.FechaCreacion,
            UsuaModifica = factura.UsuaModifica,
            FechaModifica = factura.FechaModifica,
            
            Detalles = factura.FacturaServicioDetalles
                .OrderBy(x => x.Id)
                .Select(d => new FacturaServicioDetalleDto
                {
                    Id = d.Id,
                    CodOperacion = d.CodOperacion,
                    IdOperacion = d.IdOperacion,
                    ImporteServicio = d.ImporteServicio,
                    Activo = d.Activo
                })
                .ToList()
        };
    }


    public async Task<List<OperacionFacturableDto>>
        BuscarDisponiblesAsync(
            string moneda,
            string? texto,
            int? idFacturaActual = null)
    {
        moneda = moneda?.Trim().ToUpperInvariant() ?? "";

        if (moneda != "MN" && moneda != "US")
            return new();

        await using var context =
            await _contextFactory.CreateDbContextAsync();

        var garantiaQuery = context.Garantia
            .AsNoTracking()
            .Where(g =>
                g.Activo == true &&
                g.CostoServicio.HasValue &&
                g.CostoServicio.Value > 0 &&
                g.Moneda == moneda &&
                !context.FacturaServicioDetalles.Any(d =>
                    d.Activo &&
                    d.CodOperacion == "GAR" &&
                    d.IdOperacion == g.Id &&
                    (!idFacturaActual.HasValue ||
                     d.IdFactura != idFacturaActual.Value)));

        var movimientoQuery = context.Movimientos
            .AsNoTracking()
            .Where(m =>
                m.Activo == true &&
                m.CostoServicio.HasValue &&
                m.CostoServicio.Value > 0 &&
                m.Moneda == moneda &&
                !context.FacturaServicioDetalles.Any(d =>
                    d.Activo &&
                    d.CodOperacion == "KAR" &&
                    d.IdOperacion == m.Id &&
                    (!idFacturaActual.HasValue ||
                     d.IdFactura != idFacturaActual.Value)));

        if (!string.IsNullOrWhiteSpace(texto))
        {
            var filtro = texto.Trim();

            garantiaQuery = garantiaQuery.Where(g =>
                g.NroOrden != null &&
                g.NroOrden.Contains(filtro));

            movimientoQuery = movimientoQuery.Where(m =>
                m.NroGuia != null &&
                m.NroGuia.Contains(filtro));
        }

        var garantias = await garantiaQuery
            .OrderByDescending(g => g.Id)
            .Take(100)
            .Select(g => new
            {
                g.Id,
                g.NroOrden,
                g.Cliente,
                g.CostoServicio,
                g.Moneda
            })
            .ToListAsync();

        var movimientos = await movimientoQuery
            .OrderByDescending(m => m.Id)
            .Take(100)
            .Select(m => new
            {
                m.Id,
                m.NroGuia,
                m.Cliente,
                m.CostoServicio,
                m.Moneda
            })
            .ToListAsync();

        var resultado = new List<OperacionFacturableDto>();

        resultado.AddRange(garantias.Select(g =>
            new OperacionFacturableDto
            {
                CodOperacion = "GAR",
                IdOperacion = g.Id,
                Descripcion =
                    $"Garantía #{g.Id} - Orden {g.NroOrden} - {g.Cliente}",
                CostoServicio = g.CostoServicio!.Value,
                Moneda = g.Moneda!.Trim()
            }));

        resultado.AddRange(movimientos.Select(m =>
            new OperacionFacturableDto
            {
                CodOperacion = "KAR",
                IdOperacion = m.Id,
                Descripcion =
                    $"Kardex #{m.Id} - Guía {m.NroGuia} - {m.Cliente}",
                CostoServicio = m.CostoServicio!.Value,
                Moneda = m.Moneda!.Trim()
            }));

        return resultado
            .OrderBy(x => x.CodOperacion)
            .ThenByDescending(x => x.IdOperacion)
            .ToList();
    }


    public async Task<List<OperacionFacturableDto>>
        BuscarOperacionesAsync(
            BuscarOperacionFacturableDto filtro)
    {
        if (filtro.CodOperacion != "GAR" &&
            filtro.CodOperacion != "KAR")
            throw new InvalidOperationException(
                "Tipo de operación no válido.");

        if (filtro.Moneda != "MN" &&
            filtro.Moneda != "US")
            throw new InvalidOperationException(
                "Moneda no válida.");

        if (filtro.FechaDesde.HasValue &&
            filtro.FechaHasta.HasValue &&
            filtro.FechaDesde.Value.Date >
            filtro.FechaHasta.Value.Date)
            throw new InvalidOperationException(
                "La fecha desde no puede superar la fecha hasta.");

        await using var context =
            await _contextFactory.CreateDbContextAsync();

        var codigo = filtro.Codigo?.Trim();
        var desde = filtro.FechaDesde?.Date;
        var hastaExclusiva =
            filtro.FechaHasta?.Date.AddDays(1);

        if (filtro.CodOperacion == "GAR")
        {
            var query = context.Garantia
                .AsNoTracking()
                .Where(g =>
                    g.Activo == true &&
                    g.CostoServicio.HasValue &&
                    g.CostoServicio.Value > 0 &&
                    g.Moneda == filtro.Moneda &&
                    !context.FacturaServicioDetalles.Any(d =>
                        d.Activo &&
                        d.CodOperacion == "GAR" &&
                        d.IdOperacion == g.Id &&
                        (!filtro.IdFacturaActual.HasValue ||
                         d.IdFactura != filtro.IdFacturaActual.Value)));

            if (desde.HasValue)
            {
                query = query.Where(g =>
                    g.FechaCreacion >= desde.Value);
            }

            if (hastaExclusiva.HasValue)
            {
                query = query.Where(g =>
                    g.FechaCreacion < hastaExclusiva.Value);
            }

            if (!string.IsNullOrWhiteSpace(codigo))
            {
                query = query.Where(g =>
                    g.Id.ToString().Contains(codigo) ||
                    (g.NroOrden != null &&
                     g.NroOrden.Contains(codigo)) ||
                    (g.NroGuia != null &&
                     g.NroGuia.Contains(codigo)) ||
                    (g.Cliente != null &&
                     g.Cliente.Contains(codigo)));
            }

            var datos = await query
                .OrderByDescending(g => g.Id)
                .Take(300)
                .Select(g => new
                {
                    g.Id,
                    g.NroOrden,
                    g.Cliente,
                    g.CostoServicio,
                    g.Moneda
                })
                .ToListAsync();

            return datos.Select(g => new OperacionFacturableDto
            {
                CodOperacion = "GAR",
                IdOperacion = g.Id,
                Descripcion =
                    $"Orden: {g.NroOrden ?? "-"} | " +
                    $"{g.Cliente ?? "Sin cliente"}",
                CostoServicio = g.CostoServicio!.Value,
                Moneda = g.Moneda!.Trim()
            }).ToList();
        }

        var movimientos = context.Movimientos
            .AsNoTracking()
            .Where(m =>
                m.Activo == true &&
                m.CostoServicio.HasValue &&
                m.CostoServicio.Value > 0 &&
                m.Moneda == filtro.Moneda &&
                !context.FacturaServicioDetalles.Any(d =>
                    d.Activo &&
                    d.CodOperacion == "KAR" &&
                    d.IdOperacion == m.Id &&
                    (!filtro.IdFacturaActual.HasValue ||
                     d.IdFactura != filtro.IdFacturaActual.Value)));

        if (desde.HasValue)
        {
            movimientos = movimientos.Where(m =>
                m.FechaCreacion >= desde.Value);
        }

        if (hastaExclusiva.HasValue)
        {
            movimientos = movimientos.Where(m =>
                m.FechaCreacion < hastaExclusiva.Value);
        }

        if (!string.IsNullOrWhiteSpace(codigo))
        {
            movimientos = movimientos.Where(m =>
                m.Id.ToString().Contains(codigo) ||
                (m.NroGuia != null &&
                 m.NroGuia.Contains(codigo)) ||
                (m.SerieGuia != null &&
                 m.SerieGuia.Contains(codigo)) ||
                (m.Cliente != null &&
                 m.Cliente.Contains(codigo)));
        }

        var datosMovimientos = await movimientos
            .OrderByDescending(m => m.Id)
            .Take(300)
            .Select(m => new
            {
                m.Id,
                m.NroGuia,
                m.SerieGuia,
                m.Cliente,
                m.CostoServicio,
                m.Moneda
            })
            .ToListAsync();

        return datosMovimientos.Select(m =>
            new OperacionFacturableDto
            {
                CodOperacion = "KAR",
                IdOperacion = m.Id,
                Descripcion =
                    $"Guía: {m.SerieGuia}-{m.NroGuia} | " +
                    $"{m.Cliente ?? "Sin cliente"}",
                CostoServicio = m.CostoServicio!.Value,
                Moneda = m.Moneda!.Trim()
            }).ToList();
    }


    public async Task<bool> ActualizarEstadoPagoAsync(
        int idFactura,
        string estadoPago)
    {
        // ==========================================
        // 1. VALIDACIONES
        // ==========================================

        if (idFactura <= 0)
        {
            throw new ArgumentException(
                "El identificador de la factura no es válido.");
        }

        estadoPago = estadoPago?.Trim().ToUpperInvariant()
            ?? string.Empty;

        if (estadoPago != "P" && estadoPago != "C")
        {
            throw new ArgumentException(
                "El estado de pago debe ser P o C.");
        }

        // ==========================================
        // 2. CONEXIÓN A SQL SERVER
        // ==========================================

        await using var context =
            await _contextFactory.CreateDbContextAsync();

        // ==========================================
        // 3. ACTUALIZAR ESTADO DE PAGO
        // ==========================================

        int registrosActualizados = await context
            .FacturaServicios
            .Where(f =>
                f.Id == idFactura &&
                f.Estado == "R")
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(
                    f => f.EstadoPago,
                    estadoPago));

        // ==========================================
        // 4. RETORNAR RESULTADO
        // ==========================================

        return registrosActualizados > 0;
    }


}
