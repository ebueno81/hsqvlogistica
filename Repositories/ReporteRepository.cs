using HsqvLogistica.Data;
using HsqvLogistica.Models.DTOs.Reportes;
using HsqvLogistica.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace HsqvLogistica.Repositories;

public class ReporteRepository : IReporteRepository
{
    private readonly StoreDbContext _context;

    public ReporteRepository(StoreDbContext context)
    {
        _context = context;
    }

    public async Task<List<ReporteStockDto>> ObtenerReporteStockAsync(
    ReporteStockFilterDto filtro)
    {
        var query =
            _context.Articulos
            .Include(x => x.IdLineaNavigation)
            .AsQueryable();

        if (filtro.IdLinea.HasValue)
        {
            query = query.Where(x =>
                x.IdLinea == filtro.IdLinea.Value);
        }

        var datos =
            await query
            .OrderBy(x => x.IdLineaNavigation.Descripcion)
            .ThenBy(x => x.Descripcion)
            .Select(x => new ReporteStockDto
            {
                Codigo = x.Codigo,
                Articulo = x.Descripcion,
                Linea = x.IdLineaNavigation.Descripcion,
                Stock = x.Stock ?? 0,
                Observacion = x.Detalles
            })
            .ToListAsync();

        return datos;
    }

    public async Task<List<ReporteKardexDto>> ObtenerReporteKardexAsync(
            ReporteKardexFilterDto filtro)
    {
        try
        {
            return await _context.ReporteKardex
            .FromSqlInterpolated($@"
            EXEC dbo.sp_KardexArticulos
                @FechaInicio={filtro.FechaDesde},
                @FechaFin={filtro.FechaHasta},
                @IdAlmacen={filtro.IdAlmacen},
                @IdLinea={filtro.IdLinea},
                @IdArticulo={filtro.IdArticulo}")
            .AsNoTracking()
            .ToListAsync();
        } catch (Exception ex)
        {
            // Manejar la excepción según sea necesario
            throw new Exception("Error al ejecutar el procedimiento almacenado sp_KardexArticulos.", ex);
        }
    }

    public async Task<List<ReporteGarantiaDto>> ObtenerReporteGarantiasAsync(
        ReporteGarantiaFilterDto filtro)
    {
        // ====================================
        // 1. CONSULTAR CABECERA DE GARANTÍAS
        // ====================================

        var query = _context.Garantia
            .AsNoTracking()
            .AsQueryable();

        // ====================================
        // 2. FILTRO POR FECHA DE DESPACHO
        // ====================================

        if (filtro.FechaDesde != null)
        {
            var fechaDesde =
                DateOnly.FromDateTime(filtro.FechaDesde);

            query = query.Where(x =>
                x.FechaDespacho >= fechaDesde);
        }

        if (filtro.FechaHasta != null)
        {
            var fechaHasta =
                DateOnly.FromDateTime(filtro.FechaHasta);

            query = query.Where(x =>
                x.FechaDespacho <= fechaHasta);
        }

        // ====================================
        // 3. FILTRO POR ESTADO
        // ====================================

        if (filtro.Estado.HasValue)
        {
            query = query.Where(x =>
                x.Estado == filtro.Estado.Value);
        }

        // ====================================
        // 4. RESULTADO CON FACTURACIÓN
        // ====================================

        return await query
            .OrderByDescending(x => x.Id)
            .Select(x => new ReporteGarantiaDto
            {
                Numero = x.Id,

                FechaDespacho = x.FechaDespacho,

                FechaEntrega = x.FechaEntrega,

                Cliente = x.Cliente,

                EmpresaServicio = x.EmpServ,

                NumeroSerie = x.NroSerie,

                NumeroGuia = x.NroGuia,

                Observacion = x.Detalles,

                Estado = x.Estado
                    ? "Cerrada"
                    : "Pendiente",

                // ====================================
                // COSTO INDIVIDUAL DE LA GARANTÍA
                // ====================================

                CostoServicio = x.CostoServicio,

                Moneda = x.Moneda,

                // ====================================
                // FACTURA ASOCIADA A LA GARANTÍA
                // ====================================

                NroFactura = _context.FacturaServicioDetalles
                    .Where(d =>
                        d.CodOperacion == "GAR" &&
                        d.IdOperacion == x.Id &&
                        d.Activo &&
                        d.IdFacturaNavigation.Estado == "R")
                    .OrderByDescending(d => d.IdFactura)
                    .Select(d => d.IdFacturaNavigation.NroFactura)
                    .FirstOrDefault()
            })
            .ToListAsync();
    }

    public async Task<List<ReporteSalidaDto>> ObtenerReporteSalidasAsync(
        ReporteKardexFilterDto filtro)
    {
        var fechaDesde = DateOnly.FromDateTime(filtro.FechaDesde);
        var fechaHasta = DateOnly.FromDateTime(filtro.FechaHasta);

        var query = _context.MovimientoDetalles
            .Where(d =>
                d.Activo == true &&
                d.IdMovNavigation != null &&
                d.IdMovNavigation.Activo == true &&
                d.IdMovNavigation.IdAlmacen == filtro.IdAlmacen &&
                d.IdMovNavigation.Fecha.HasValue &&
                d.IdMovNavigation.Fecha >= fechaDesde &&
                d.IdMovNavigation.Fecha <= fechaHasta &&
                d.IdMovNavigation.IdMotivoNavigation != null &&
                d.IdMovNavigation.IdMotivoNavigation.TipoMov == "SAL");

        if (filtro.IdArticulo.HasValue)
            query = query.Where(x => x.IdArticulo == filtro.IdArticulo);

        if (filtro.IdLinea.HasValue)
            query = query.Where(x => x.IdArticuloNavigation.IdLinea == filtro.IdLinea);

        try
        {
            return await query

            .OrderBy(x => x.IdArticuloNavigation.Descripcion)
            .ThenBy(x => x.IdMovNavigation.Fecha)

            .Select(x => new ReporteSalidaDto
            {
                Codigo = x.IdArticuloNavigation.Codigo,

                Linea = x.IdArticuloNavigation.IdLineaNavigation.Descripcion,

                Articulo = x.IdArticuloNavigation.Descripcion,

                Fecha = (DateTime)(x.IdMovNavigation.Fecha.HasValue
                ? x.IdMovNavigation.Fecha.Value.ToDateTime(TimeOnly.MinValue)
                : (DateTime?)null),

                Motivo = x.IdMovNavigation.IdMotivoNavigation.Descripcion,

                Guia =
                    (x.IdMovNavigation.SerieGuia ?? "") +
                    (
                        string.IsNullOrWhiteSpace(x.IdMovNavigation.NroGuia)
                        ? ""
                        : "-" + x.IdMovNavigation.NroGuia
                    ),

                Cliente = x.IdMovNavigation.Cliente,

                Cantidad = (decimal)x.Cantidad,

                Detalles = x.IdMovNavigation.Detalles

            })
            .ToListAsync();
        } catch (Exception ex)
        {
            // Manejar la excepción según sea necesario
            throw new Exception("Error al obtener el reporte de salidas.", ex);
        }
    }

    public async Task<List<ReporteIngresoDto>> ObtenerReporteIngresosAsync(
        ReporteKardexFilterDto filtro)
    {
        var fechaDesde = DateOnly.FromDateTime(filtro.FechaDesde);
        var fechaHasta = DateOnly.FromDateTime(filtro.FechaHasta);

        var query = _context.MovimientoDetalles
            .Where(d =>
                d.Activo == true &&
                d.IdMovNavigation != null &&
                d.IdMovNavigation.Activo == true &&
                d.IdMovNavigation.IdAlmacen == filtro.IdAlmacen &&
                d.IdMovNavigation.Fecha >= fechaDesde &&
                d.IdMovNavigation.Fecha <= fechaHasta &&
                d.IdMovNavigation.IdMotivoNavigation != null &&
                d.IdMovNavigation.IdMotivoNavigation.TipoMov == "ING");

        if (filtro.IdArticulo.HasValue)
            query = query.Where(x => x.IdArticulo == filtro.IdArticulo);

        if (filtro.IdLinea.HasValue)
            query = query.Where(x => x.IdArticuloNavigation.IdLinea == filtro.IdLinea);

        return await query
            .OrderBy(x => x.IdArticuloNavigation.Descripcion)
            .ThenBy(x => x.IdMovNavigation.Fecha)
            .Select(x => new ReporteIngresoDto
            {
                Codigo = x.IdArticuloNavigation.Codigo,

                Linea = x.IdArticuloNavigation.IdLineaNavigation.Descripcion,

                Articulo = x.IdArticuloNavigation.Descripcion,

                Fecha = (DateTime)(x.IdMovNavigation.Fecha.HasValue
                ? x.IdMovNavigation.Fecha.Value.ToDateTime(TimeOnly.MinValue)
                : (DateTime?)null),

                Motivo = x.IdMovNavigation.IdMotivoNavigation.Descripcion,

                Guia =
                    (x.IdMovNavigation.SerieGuia ?? "") +
                    (
                        x.IdMovNavigation.NroGuia == null ||
                        x.IdMovNavigation.NroGuia == ""
                        ? ""
                        : "-" + x.IdMovNavigation.NroGuia
                    ),

                Cliente = x.IdMovNavigation.Cliente,

                Cantidad = x.Cantidad ?? 0,

                Detalles = x.IdMovNavigation.Detalles
            })
            .ToListAsync();
    }


    public async Task<List<ReportePedidoDetalleDto>> ObtenerReportePedidosAsync(
        ReportePedidoFilterDto filtro)
    {
        var query = _context.Pedidos
            .AsNoTracking()
            .AsQueryable();

        // FECHA DESDE
        if (filtro.FechaDesde.HasValue)
        {
            query = query.Where(p =>
                p.FechaEntrega >= filtro.FechaDesde.Value);
        }

        // FECHA HASTA
        if (filtro.FechaHasta.HasValue)
        {
            query = query.Where(p =>
                p.FechaEntrega <= filtro.FechaHasta.Value);
        }

        // ESTADO DEL PEDIDO
        // Null significa TODOS
        if (filtro.Estado.HasValue)
        {
            query = query.Where(p =>
                p.Estado == filtro.Estado.Value);
        }

        // CLIENTE
        // Vacío significa TODOS
        if (!string.IsNullOrWhiteSpace(filtro.Cliente))
        {
            string cliente = filtro.Cliente.Trim();

            query = query.Where(p =>
                p.Cliente != null &&
                p.Cliente.Contains(cliente));
        }

        // CONSULTAR PEDIDOS CON SUS ARTÍCULOS
        var datos = await query
            .SelectMany(
                p => p.PedidoDetalles,
                (p, d) => new ReportePedidoDetalleDto
                {
                    IdPedido = p.Id,

                    FechaEntrega = p.FechaEntrega,

                    Cliente = p.Cliente,

                    Estado = p.Estado,

                    Activo = p.Activo,

                    CodigoArticulo = d.IdArticuloNavigation != null
                        ? d.IdArticuloNavigation.Codigo
                        : null,

                    DescripcionArticulo = d.IdArticuloNavigation != null
                        ? d.IdArticuloNavigation.Descripcion
                        : null,

                    Cantidad = d.Cantidad ?? 0
                })
            .OrderByDescending(x => x.IdPedido)
            .ThenBy(x => x.CodigoArticulo)
            .ToListAsync();

        return datos;
    }



    public async Task<List<ReporteFacturaServicioDto>>
        ObtenerReporteFacturasAsync(
            ReporteFacturaServicioFilterDto filtro)
    {
        if (filtro.FechaDesde > filtro.FechaHasta)
        {
            throw new ArgumentException(
                "La fecha inicial no puede superar la fecha final.");
        }

        // Utilizar el DbContext que ya tiene ReporteRepository.
        var query = _context.FacturaServicios
            .AsNoTracking()
            .AsQueryable();

        // ==========================================
        // FILTRO POR FECHA DE FACTURA
        // ==========================================

        query = query.Where(f =>
            f.FechaFactura >= filtro.FechaDesde &&
            f.FechaFactura <= filtro.FechaHasta);

        // ==========================================
        // FILTRO POR NÚMERO DE FACTURA
        // ==========================================

        if (!string.IsNullOrWhiteSpace(filtro.NroFactura))
        {
            var numero = filtro.NroFactura.Trim();

            query = query.Where(f =>
                f.NroFactura.Contains(numero));
        }

        // ==========================================
        // FILTRO POR ESTADO
        // ==========================================

        switch (filtro.Estado?.Trim().ToUpperInvariant())
        {
            case "R":
                query = query.Where(f =>
                    f.Estado == "R");
                break;

            case "A":
                query = query.Where(f =>
                    f.Estado == "A");
                break;

            case "C":
                query = query.Where(f =>
                    f.Estado == "R" &&
                    f.EstadoPago == "C");
                break;

            case "P":
                query = query.Where(f =>
                    f.Estado == "R" &&
                    f.EstadoPago == "P");
                break;

            case "TOD":
                break;
        }

        // ==========================================
        // CONSULTAR CABECERAS Y DETALLES
        // ==========================================

        var facturas = await query
            .OrderByDescending(f => f.FechaFactura)
            .ThenByDescending(f => f.Id)
            .Include(f => f.FacturaServicioDetalles)
            .ToListAsync();

        // ==========================================
        // CONVERTIR A DTO DEL REPORTE
        // ==========================================

        return facturas.Select(f => new ReporteFacturaServicioDto
        {
            Id = f.Id,
            NroFactura = f.NroFactura,
            FechaFactura = f.FechaFactura,
            Moneda = f.Moneda,
            ImporteTotal = f.ImporteTotal,
            Estado = f.Estado,
            EstadoPago = f.EstadoPago,
            Observaciones = f.Observaciones,

            Detalles = f.FacturaServicioDetalles
                .Where(d => d.Activo)
                .OrderBy(d => d.Id)
                .Select(d => new ReporteFacturaServicioDetalleDto
                {
                    Id = d.Id,
                    CodOperacion = d.CodOperacion,
                    IdOperacion = d.IdOperacion,
                    ImporteServicio = d.ImporteServicio,
                    Activo = d.Activo
                })
                .ToList()
        }).ToList();
    }


    public async Task<List<ReporteFacturaServicioDto>>
        ObtenerReporteFacturasDetalladoAsync(
            ReporteFacturaServicioFilterDto filtro)
    {
        // ==========================================
        // 1. OBTENER FACTURAS Y SERVICIOS
        // ==========================================

        var facturas = await ObtenerReporteFacturasAsync(filtro);

        if (facturas.Count == 0)
            return facturas;

        var detalles = facturas
            .SelectMany(f => f.Detalles)
            .ToList();

        // ==========================================
        // 2. IDENTIFICAR GARANTÍAS Y KARDEX
        // ==========================================

        var idsGarantias = detalles
            .Where(x => x.CodOperacion == "GAR")
            .Select(x => x.IdOperacion)
            .Distinct()
            .ToList();

        var idsMovimientos = detalles
            .Where(x => x.CodOperacion == "KAR")
            .Select(x => x.IdOperacion)
            .Distinct()
            .ToList();

        // ==========================================
        // 3. CONSULTAR GARANTÍAS
        // ==========================================

        var garantias = await _context.Garantia
            .AsNoTracking()
            .Where(g => idsGarantias.Contains(g.Id))
            .Select(g => new
            {
                g.Id,
                g.Cliente,
                g.NroOrden,
                g.NroSerie,
                g.NroGuia,
                g.Detalles
            })
            .ToDictionaryAsync(g => g.Id);

        // ==========================================
        // 4. CONSULTAR MOVIMIENTOS
        // ==========================================

        var movimientos = await _context.Movimientos
            .AsNoTracking()
            .Where(m => idsMovimientos.Contains(m.Id))
            .Select(m => new
            {
                m.Id,
                m.Cliente,
                m.SerieGuia,
                m.NroGuia
            })
            .ToDictionaryAsync(m => m.Id);

        // ==========================================
        // 5. COMPLETAR DATOS DE CADA SERVICIO
        // ==========================================

        foreach (var factura in facturas)
        {
            foreach (var detalle in factura.Detalles)
            {
                if (detalle.CodOperacion == "GAR")
                {
                    if (garantias.TryGetValue(
                        detalle.IdOperacion,
                        out var garantia))
                    {
                        detalle.Cliente = garantia.Cliente;

                        detalle.Referencia =
                            !string.IsNullOrWhiteSpace(garantia.NroOrden)
                                ? $"Orden: {garantia.NroOrden}"
                                : $"Guía: {garantia.NroSerie}-{garantia.NroGuia}";

                        detalle.DescripcionServicio =
                            !string.IsNullOrWhiteSpace(garantia.Detalles)
                                ? garantia.Detalles
                                : $"Servicio de garantía #{garantia.Id}";
                    }
                    else
                    {
                        detalle.DescripcionServicio =
                            $"Garantía #{detalle.IdOperacion}";
                    }
                }
                else if (detalle.CodOperacion == "KAR")
                {
                    if (movimientos.TryGetValue(
                        detalle.IdOperacion,
                        out var movimiento))
                    {
                        detalle.Cliente = movimiento.Cliente;

                        detalle.Referencia =
                            $"Guía: {movimiento.SerieGuia}-{movimiento.NroGuia}";

                        detalle.DescripcionServicio =
                            $"Servicio de Kardex #{movimiento.Id}";
                    }
                    else
                    {
                        detalle.DescripcionServicio =
                            $"Kardex #{detalle.IdOperacion}";
                    }
                }
            }
        }

        return facturas;
    }



    public async Task<List<ReporteSalidaServicioDto>>
        ObtenerReporteSalidasServiciosAsync(
            ReporteKardexFilterDto filtro)
    {
        // ==========================================
        // 1. VALIDAR FECHAS
        // ==========================================

        if (filtro.FechaDesde.Date > filtro.FechaHasta.Date)
        {
            throw new ArgumentException(
                "La fecha inicial no puede superar la fecha final.");
        }

        // ==========================================
        // 2. CONSULTAR MOVIMIENTOS DE SALIDA
        // ==========================================


        var query = _context.Movimientos
            .AsNoTracking()
            .Where(m =>
                m.Activo == true &&
                m.IdMotivoNavigation != null &&
                m.IdMotivoNavigation.TipoMov == "SAL");

        // ==========================================
        // 3. FILTRAR POR FECHA
        // ==========================================

        var fechaDesde = DateOnly.FromDateTime(
            filtro.FechaDesde);

        var fechaHasta = DateOnly.FromDateTime(
            filtro.FechaHasta);

        query = query.Where(m =>
            m.Fecha >= fechaDesde &&
            m.Fecha <= fechaHasta);

        // ==========================================
        // 4. CONSULTAR CABECERAS Y FACTURACIÓN
        // ==========================================

        return await query
            .OrderByDescending(m => m.Fecha)
            .ThenByDescending(m => m.Id)
            .Select(m => new ReporteSalidaServicioDto
            {
                IdMovimiento = m.Id,

                Fecha = m.Fecha,

                Cliente = m.Cliente,

                SerieGuia = m.SerieGuia,

                NroGuia = m.NroGuia,

                Motivo = m.IdMotivoNavigation!.Descripcion,

                // Costo propio del movimiento
                CostoServicio = m.CostoServicio,

                Moneda = m.Moneda,

                // Factura registrada asociada al Kardex
                NroFactura = _context.FacturaServicioDetalles
                    .Where(d =>
                        d.CodOperacion == "KAR" &&
                        d.IdOperacion == m.Id &&
                        d.Activo &&
                        d.IdFacturaNavigation.Estado == "R")
                    .OrderByDescending(d => d.IdFactura)
                    .Select(d =>
                        d.IdFacturaNavigation.NroFactura)
                    .FirstOrDefault()
            })
            .ToListAsync();
    }

}