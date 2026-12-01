using ClosedXML.Excel;
using HsqvLogistica.Common.Constants;
using HsqvLogistica.Models.DTOs.Reportes;
using HsqvLogistica.Repositories.Interfaces;
using HsqvLogistica.Services.Interfaces;

namespace HsqvLogistica.Services;

public class ReporteService : IReporteService
{
    private readonly IReporteRepository _repository;
    private readonly IConfigurationService _configurationService;

    public ReporteService(IReporteRepository repository, IConfigurationService configurationService)
    {
        _repository = repository;
        _configurationService = configurationService;
    }

    public async Task<byte[]> ExportarStockExcelAsync(
    ReporteStockFilterDto filtro)
    {
        var empresa = await ObtenerEmpresaAsync();

        var datos = await _repository.ObtenerReporteStockAsync(filtro);

        using var workbook = new XLWorkbook();

        var worksheet = workbook.Worksheets.Add("Stock");

        // Título
        worksheet.Cell(1, 1).Value = empresa;
        worksheet.Cell(2, 1).Value = "Reporte de Stock";
        worksheet.Cell(3, 1).Value = $"Fecha: {DateTime.Now:dd/MM/yyyy HH:mm}";

        worksheet.Range("A1:E1").Merge();
        worksheet.Range("A2:E2").Merge();
        worksheet.Range("A3:E3").Merge();

        worksheet.Cell(1, 1).Style.Font.Bold = true;
        worksheet.Cell(1, 1).Style.Font.FontSize = 18;

        worksheet.Cell(2, 1).Style.Font.Bold = true;
        worksheet.Cell(2, 1).Style.Font.FontSize = 14;

        // Encabezados
        var fila = 5;

        worksheet.Cell(fila, 1).Value = "Código";
        worksheet.Cell(fila, 2).Value = "Artículo";
        worksheet.Cell(fila, 3).Value = "Línea";
        worksheet.Cell(fila, 4).Value = "Stock";
        worksheet.Cell(fila, 5).Value = "Observación";

        var encabezado = worksheet.Range(fila, 1, fila, 5);

        encabezado.Style.Font.Bold = true;
        encabezado.Style.Fill.BackgroundColor = XLColor.SteelBlue;
        encabezado.Style.Font.FontColor = XLColor.White;
        encabezado.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

        // Datos
        fila++;

        foreach (var item in datos)
        {
            worksheet.Cell(fila, 1).Value = item.Codigo;
            worksheet.Cell(fila, 2).Value = item.Articulo;
            worksheet.Cell(fila, 3).Value = item.Linea;
            worksheet.Cell(fila, 4).Value = item.Stock;
            worksheet.Cell(fila, 5).Value = item.Observacion;

            fila++;
        }

        // Bordes
        worksheet.Range(5, 1, fila - 1, 5)
                 .Style.Border.OutsideBorder = XLBorderStyleValues.Thin;

        worksheet.Range(5, 1, fila - 1, 5)
                 .Style.Border.InsideBorder = XLBorderStyleValues.Thin;

        // Autofiltro
        worksheet.Range(5, 1, fila - 1, 5)
                 .SetAutoFilter();

        // Congelar encabezado
        worksheet.SheetView.FreezeRows(5);

        // Ajustar columnas automáticamente
        worksheet.Columns().AdjustToContents();

        using var stream = new MemoryStream();

        workbook.SaveAs(stream);

        return stream.ToArray();
    }

    public async Task<byte[]> ExportarKardexExcelAsync(ReporteKardexFilterDto filtro)
    {
        var datos = await _repository.ObtenerReporteKardexAsync(filtro);

        using var workbook = new XLWorkbook();

        var ws = workbook.Worksheets.Add("Kardex");

        var empresa = await ObtenerEmpresaAsync();
        
        #region Titulo

        ws.Cell("A1").Value = empresa;
        ws.Range("A1:L1").Merge();
        ws.Cell("A1").Style.Font.Bold = true;
        ws.Cell("A1").Style.Font.FontSize = 18;
        ws.Cell("A1").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

        ws.Cell("A2").Value = "REPORTE DE KARDEX DE ARTÍCULOS";
        ws.Range("A2:L2").Merge();
        ws.Cell("A2").Style.Font.Bold = true;
        ws.Cell("A2").Style.Font.FontSize = 15;
        ws.Cell("A2").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

        ws.Cell("A3").Value =
            $"Rango de Fechas: {filtro.FechaDesde:dd/MM/yyyy}  al  {filtro.FechaHasta:dd/MM/yyyy}";

        ws.Range("A3:L3").Merge();
        ws.Cell("A3").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        ws.Cell("A3").Style.Font.Italic = true;

        #endregion

        #region Encabezados

        ws.Cell(5, 1).Value = "Id";
        ws.Cell(5, 2).Value = "Pedido";
        ws.Cell(5, 3).Value = "Código";
        ws.Cell(5, 4).Value = "Línea";
        ws.Cell(5, 5).Value = "Artículo";
        ws.Cell(5, 6).Value = "Fecha";
        ws.Cell(5, 7).Value = "Tipo";
        ws.Cell(5, 8).Value = "Motivo";
        ws.Cell(5, 9).Value = "Guía";
        ws.Cell(5, 10).Value = "Cliente";
        ws.Cell(5, 11).Value = "Ingreso";
        ws.Cell(5, 12).Value = "Salida";
        ws.Cell(5, 13).Value = "Saldo";
        ws.Cell(5, 14).Value = "Detalles";

        var header = ws.Range(5, 1, 5, 14);

        header.Style.Font.Bold = true;
        header.Style.Font.FontColor = XLColor.White;
        header.Style.Fill.BackgroundColor = XLColor.FromHtml("#1F4E78");

        header.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        header.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;

        header.Style.Border.TopBorder = XLBorderStyleValues.Thin;
        header.Style.Border.BottomBorder = XLBorderStyleValues.Thin;
        header.Style.Border.LeftBorder = XLBorderStyleValues.Thin;
        header.Style.Border.RightBorder = XLBorderStyleValues.Thin;

        #endregion

        #region Datos

        int fila = 6;

        foreach (var item in datos)
        {
            ws.Cell(fila, 1).Value = item.IdKardex;
            ws.Cell(fila, 2).Value = item.IdPedido;
            ws.Cell(fila, 3).Value = item.Codigo;
            ws.Cell(fila, 4).Value = item.Linea;
            ws.Cell(fila, 5).Value = item.Articulo;
            ws.Cell(fila, 6).Value = item.Fecha;
            ws.Cell(fila, 7).Value = item.TipoMov;
            ws.Cell(fila, 8).Value = item.Motivo;
            ws.Cell(fila, 9).Value = item.Guia;
            ws.Cell(fila, 10).Value = item.Cliente;
            ws.Cell(fila, 11).Value = item.ING;
            ws.Cell(fila, 12).Value = item.SAL;
            ws.Cell(fila, 13).Value = item.Saldo;
            ws.Cell(fila, 14).Value = item.Detalles;

            fila++;
        }

        #endregion

        #region Formatos

        ws.Column(6).Style.DateFormat.Format = "dd/MM/yyyy";

        ws.Column(11).Style.NumberFormat.Format = "#,##0.00";
        ws.Column(12).Style.NumberFormat.Format = "#,##0.00";
        ws.Column(13).Style.NumberFormat.Format = "#,##0.00";

        ws.Columns().AdjustToContents();

        // Congelar encabezados
        ws.SheetView.FreezeRows(5);

        // Autofiltro
        ws.Range(5, 1, fila - 1, 12).SetAutoFilter();

        #endregion

        using var stream = new MemoryStream();

        workbook.SaveAs(stream);

        return stream.ToArray();
    }


    public async Task<byte[]> ExportarGarantiasExcelAsync(
        ReporteGarantiaFilterDto filtro)
    {
        // ==========================================
        // 1. OBTENER DATOS
        // ==========================================

        var datos = await _repository
            .ObtenerReporteGarantiasAsync(filtro);

        if (datos.Count == 0)
            return Array.Empty<byte>();

        var empresa = await ObtenerEmpresaAsync();

        using var workbook = new XLWorkbook();

        var ws = workbook.Worksheets.Add("Garantías");

        // ==========================================
        // 2. TÍTULOS
        // ==========================================

        ws.Cell("A1").Value = empresa;

        ws.Cell("A2").Value =
            "REPORTE DE GARANTÍAS - SERVICIOS";

        ws.Cell("A3").Value =
            $"Generado: {DateTime.Now:dd/MM/yyyy HH:mm}";

        ws.Cell("A4").Value =
            $"Desde: {filtro.FechaDesde:dd/MM/yyyy}  " +
            $"Hasta: {filtro.FechaHasta:dd/MM/yyyy}";

        ws.Range("A1:L1").Merge();
        ws.Range("A2:L2").Merge();
        ws.Range("A3:L3").Merge();
        ws.Range("A4:L4").Merge();

        ws.Cell("A1").Style.Font.Bold = true;
        ws.Cell("A1").Style.Font.FontSize = 18;

        ws.Cell("A2").Style.Font.Bold = true;
        ws.Cell("A2").Style.Font.FontSize = 14;

        ws.Cell("A3").Style.Font.FontColor =
            XLColor.DimGray;

        ws.Cell("A4").Style.Font.Italic = true;

        // ==========================================
        // 3. ENCABEZADOS
        // ==========================================

        int filaEncabezado = 6;

        string[] columnas =
        {
        "N.º Garantía",
        "Fecha Despacho",
        "Fecha Entrega",
        "Cliente",
        "Empresa Servicio",
        "Serie Guía",
        "N.º Guía",
        "Observaciones",
        "Estado",
        "Costo Servicio",
        "Moneda",
        "N.º Factura"
    };

        for (int i = 0; i < columnas.Length; i++)
        {
            ws.Cell(filaEncabezado, i + 1).Value =
                columnas[i];
        }

        var encabezado = ws.Range(
            filaEncabezado, 1,
            filaEncabezado, 12);

        encabezado.Style.Font.Bold = true;
        encabezado.Style.Font.FontColor = XLColor.White;
        encabezado.Style.Fill.BackgroundColor =
            XLColor.SteelBlue;

        encabezado.Style.Alignment.Horizontal =
            XLAlignmentHorizontalValues.Center;

        // ==========================================
        // 4. DATOS DE GARANTÍAS
        // ==========================================

        int fila = filaEncabezado + 1;

        foreach (var item in datos)
        {
            // ID GARANTÍA
            ws.Cell(fila, 1).Value = item.Numero;

            // FECHA DESPACHO
            if (item.FechaDespacho.HasValue)
            {
                ws.Cell(fila, 2).Value =
                    item.FechaDespacho.Value
                        .ToDateTime(TimeOnly.MinValue);
            }

            // FECHA ENTREGA
            if (item.FechaEntrega.HasValue)
            {
                ws.Cell(fila, 3).Value =
                    item.FechaEntrega.Value
                        .ToDateTime(TimeOnly.MinValue);
            }

            // CLIENTE
            ws.Cell(fila, 4).Value =
                item.Cliente ?? "";

            // EMPRESA DE SERVICIO
            ws.Cell(fila, 5).Value =
                item.EmpresaServicio ?? "";

            // GUÍA
            ws.Cell(fila, 6).Value =
                item.NumeroSerie ?? "";

            ws.Cell(fila, 7).Value =
                item.NumeroGuia ?? "";

            // OBSERVACIONES
            ws.Cell(fila, 8).Value =
                item.Observacion ?? "";

            // ESTADO
            ws.Cell(fila, 9).Value =
                item.Estado ?? "";

            // COSTO DEL SERVICIO
            if (item.CostoServicio.HasValue)
            {
                ws.Cell(fila, 10).Value =
                    item.CostoServicio.Value;
            }

            // MONEDA
            ws.Cell(fila, 11).Value =
                item.Moneda?.Trim() == "US"
                    ? "US$"
                    : "S/";

            // NÚMERO DE FACTURA
            ws.Cell(fila, 12).Value =
                item.NroFactura ?? "";

            fila++;
        }

        // ==========================================
        // 5. FORMATO
        // ==========================================

        ws.Columns(2, 3)
            .Style.DateFormat.Format = "dd/MM/yyyy";

        ws.Column(10)
            .Style.NumberFormat.Format = "#,##0.00";

        int ultimaFila = fila - 1;

        var rango = ws.Range(
            filaEncabezado, 1,
            ultimaFila, 12);

        rango.Style.Border.OutsideBorder =
            XLBorderStyleValues.Thin;

        rango.Style.Border.InsideBorder =
            XLBorderStyleValues.Thin;

        rango.SetAutoFilter();

        ws.SheetView.FreezeRows(filaEncabezado);

        ws.Columns().AdjustToContents();

        // Evitar columnas demasiado anchas
        ws.Column(4).Width =
            Math.Min(ws.Column(4).Width, 45);

        ws.Column(8).Width =
            Math.Min(ws.Column(8).Width, 55);

        ws.Column(8).Style.Alignment.WrapText = true;

        // ==========================================
        // 6. GENERAR EXCEL
        // ==========================================

        using var stream = new MemoryStream();

        workbook.SaveAs(stream);

        return stream.ToArray();
    }

    public async Task<byte[]> ExportarSalidasExcelAsync(
        ReporteKardexFilterDto filtro)
    {
        var datos = await _repository.ObtenerReporteSalidasAsync(filtro);

        using var workbook = new XLWorkbook();

        var ws = workbook.Worksheets.Add("Salidas");

        var empresa = await ObtenerEmpresaAsync();

        #region Título

        ws.Cell("A1").Value = empresa;
        ws.Range("A1:I1").Merge();
        ws.Cell("A1").Style.Font.Bold = true;
        ws.Cell("A1").Style.Font.FontSize = 18;
        ws.Cell("A1").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

        ws.Cell("A2").Value = "REPORTE DE SALIDAS";
        ws.Range("A2:I2").Merge();
        ws.Cell("A2").Style.Font.Bold = true;
        ws.Cell("A2").Style.Font.FontSize = 15;
        ws.Cell("A2").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

        ws.Cell("A3").Value =
            $"Rango de Fechas: {filtro.FechaDesde:dd/MM/yyyy} al {filtro.FechaHasta:dd/MM/yyyy}";

        ws.Range("A3:I3").Merge();
        ws.Cell("A3").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        ws.Cell("A3").Style.Font.Italic = true;

        #endregion

        #region Encabezados

        ws.Cell(5, 1).Value = "Código";
        ws.Cell(5, 2).Value = "Línea";
        ws.Cell(5, 3).Value = "Artículo";
        ws.Cell(5, 4).Value = "Fecha";
        ws.Cell(5, 5).Value = "Motivo";
        ws.Cell(5, 6).Value = "Guía";
        ws.Cell(5, 7).Value = "Cliente";
        ws.Cell(5, 8).Value = "Cantidad";
        ws.Cell(5, 9).Value = "Detalles";

        var header = ws.Range(5, 1, 5, 9);

        header.Style.Font.Bold = true;
        header.Style.Font.FontColor = XLColor.White;
        header.Style.Fill.BackgroundColor = XLColor.FromHtml("#C00000");

        header.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        header.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;

        header.Style.Border.TopBorder = XLBorderStyleValues.Thin;
        header.Style.Border.BottomBorder = XLBorderStyleValues.Thin;
        header.Style.Border.LeftBorder = XLBorderStyleValues.Thin;
        header.Style.Border.RightBorder = XLBorderStyleValues.Thin;

        #endregion

        #region Datos

        int fila = 6;

        foreach (var item in datos)
        {
            ws.Cell(fila, 1).Value = item.Codigo;
            ws.Cell(fila, 2).Value = item.Linea;
            ws.Cell(fila, 3).Value = item.Articulo;
            ws.Cell(fila, 4).Value = item.Fecha;
            ws.Cell(fila, 5).Value = item.Motivo;
            ws.Cell(fila, 6).Value = item.Guia;
            ws.Cell(fila, 7).Value = item.Cliente;
            ws.Cell(fila, 8).Value = item.Cantidad;
            ws.Cell(fila, 9).Value = item.Detalles;

            fila++;
        }

        #endregion

        #region Formatos

        ws.Column(4).Style.DateFormat.Format = "dd/MM/yyyy";
        ws.Column(8).Style.NumberFormat.Format = "#,##0.00";

        ws.Columns().AdjustToContents();

        ws.SheetView.FreezeRows(5);

        ws.Range(5, 1, fila - 1, 9).SetAutoFilter();

        #endregion

        using var stream = new MemoryStream();

        workbook.SaveAs(stream);

        return stream.ToArray();
    }

    public async Task<byte[]> ExportarIngresosExcelAsync(ReporteKardexFilterDto filtro)
    {
        var datos = await _repository.ObtenerReporteIngresosAsync(filtro);

        using var workbook = new XLWorkbook();

        var ws = workbook.Worksheets.Add("Ingresos");

        var empresa = await ObtenerEmpresaAsync();

        #region Título

        ws.Cell("A1").Value = empresa;
        ws.Range("A1:I1").Merge();
        ws.Cell("A1").Style.Font.Bold = true;
        ws.Cell("A1").Style.Font.FontSize = 18;
        ws.Cell("A1").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

        ws.Cell("A2").Value = "REPORTE DE INGRESOS";
        ws.Range("A2:I2").Merge();
        ws.Cell("A2").Style.Font.Bold = true;
        ws.Cell("A2").Style.Font.FontSize = 15;
        ws.Cell("A2").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

        ws.Cell("A3").Value =
            $"Rango de Fechas: {filtro.FechaDesde:dd/MM/yyyy} al {filtro.FechaHasta:dd/MM/yyyy}";

        ws.Range("A3:I3").Merge();
        ws.Cell("A3").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        ws.Cell("A3").Style.Font.Italic = true;

        #endregion

        #region Encabezados

        ws.Cell(5, 1).Value = "Código";
        ws.Cell(5, 2).Value = "Línea";
        ws.Cell(5, 3).Value = "Artículo";
        ws.Cell(5, 4).Value = "Fecha";
        ws.Cell(5, 5).Value = "Motivo";
        ws.Cell(5, 6).Value = "Guía";
        ws.Cell(5, 7).Value = "Cliente";
        ws.Cell(5, 8).Value = "Cantidad";
        ws.Cell(5, 9).Value = "Detalles";

        var header = ws.Range(5, 1, 5, 9);

        header.Style.Font.Bold = true;
        header.Style.Font.FontColor = XLColor.White;
        header.Style.Fill.BackgroundColor = XLColor.FromHtml("#548235");

        header.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        header.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;

        header.Style.Border.TopBorder = XLBorderStyleValues.Thin;
        header.Style.Border.BottomBorder = XLBorderStyleValues.Thin;
        header.Style.Border.LeftBorder = XLBorderStyleValues.Thin;
        header.Style.Border.RightBorder = XLBorderStyleValues.Thin;

        #endregion

        #region Datos

        int fila = 6;

        foreach (var item in datos)
        {
            ws.Cell(fila, 1).Value = item.Codigo;
            ws.Cell(fila, 2).Value = item.Linea;
            ws.Cell(fila, 3).Value = item.Articulo;
            ws.Cell(fila, 4).Value = item.Fecha;
            ws.Cell(fila, 5).Value = item.Motivo;
            ws.Cell(fila, 6).Value = item.Guia;
            ws.Cell(fila, 7).Value = item.Cliente;
            ws.Cell(fila, 8).Value = item.Cantidad;
            ws.Cell(fila, 9).Value = item.Detalles;

            fila++;
        }

        #endregion

        #region Formatos

        ws.Column(4).Style.DateFormat.Format = "dd/MM/yyyy";
        ws.Column(8).Style.NumberFormat.Format = "#,##0.00";

        ws.Columns().AdjustToContents();

        ws.SheetView.FreezeRows(5);

        ws.Range(5, 1, fila - 1, 9).SetAutoFilter();

        #endregion

        using var stream = new MemoryStream();

        workbook.SaveAs(stream);

        return stream.ToArray();
    }

    private async Task<string> ObtenerEmpresaAsync()
    {
        return await _configurationService.GetAsync(ConfiguracionKeys.Empresa)
               ?? string.Empty;
    }


    public async Task<byte[]> ExportarPedidosExcelAsync(
        ReportePedidoFilterDto filtro)
    {
        // 1. Obtener los pedidos y sus artículos
        var datos = await _repository.ObtenerReportePedidosAsync(filtro);

        // No generar Excel si no existen registros
        if (datos.Count == 0)
            return Array.Empty<byte>();

        // 2. Obtener nombre de la empresa
        var empresa = await ObtenerEmpresaAsync();

        using var workbook = new XLWorkbook();

        var ws = workbook.Worksheets.Add("Pedidos");

        // 3. TÍTULO DEL REPORTE
        ws.Cell(1, 1).Value = empresa;
        ws.Cell(2, 1).Value = "REPORTE DE PEDIDOS - DETALLE DE ARTÍCULOS";
        ws.Cell(3, 1).Value =
            $"Generado: {DateTime.Now:dd/MM/yyyy HH:mm}";

        ws.Range("A1:H1").Merge();
        ws.Range("A2:H2").Merge();
        ws.Range("A3:H3").Merge();

        ws.Cell(1, 1).Style.Font.Bold = true;
        ws.Cell(1, 1).Style.Font.FontSize = 18;

        ws.Cell(2, 1).Style.Font.Bold = true;
        ws.Cell(2, 1).Style.Font.FontSize = 14;

        ws.Cell(3, 1).Style.Font.FontColor = XLColor.Gray;

        // 4. MOSTRAR LOS FILTROS APLICADOS
        string fechaDesde = filtro.FechaDesde.HasValue
            ? filtro.FechaDesde.Value.ToString("dd/MM/yyyy")
            : "Todas";

        string fechaHasta = filtro.FechaHasta.HasValue
            ? filtro.FechaHasta.Value.ToString("dd/MM/yyyy")
            : "Todas";

        string estado = filtro.Estado switch
        {
            0 => "Pendiente",
            1 => "Aprobado",
            2 => "Despacho",
            3 => "Cerrado",
            _ => "Todos"
        };

        string cliente = string.IsNullOrWhiteSpace(filtro.Cliente)
            ? "Todos"
            : filtro.Cliente.Trim();

        ws.Cell(4, 1).Value =
            $"Desde: {fechaDesde} | Hasta: {fechaHasta}";

        ws.Cell(5, 1).Value =
            $"Estado: {estado} | Cliente: {cliente}";

        ws.Range("A4:H4").Merge();
        ws.Range("A5:H5").Merge();

        ws.Range("A4:H5").Style.Font.FontColor = XLColor.DimGray;

        // 5. ENCABEZADOS
        int filaEncabezado = 7;

        ws.Cell(filaEncabezado, 1).Value = "N° Pedido";
        ws.Cell(filaEncabezado, 2).Value = "Fecha Entrega";
        ws.Cell(filaEncabezado, 3).Value = "Cliente";
        ws.Cell(filaEncabezado, 4).Value = "Estado";
        ws.Cell(filaEncabezado, 5).Value = "Vigencia";
        ws.Cell(filaEncabezado, 6).Value = "Código";
        ws.Cell(filaEncabezado, 7).Value = "Artículo";
        ws.Cell(filaEncabezado, 8).Value = "Cantidad";

        var encabezado = ws.Range(filaEncabezado, 1, filaEncabezado, 8);

        encabezado.Style.Font.Bold = true;
        encabezado.Style.Fill.BackgroundColor = XLColor.SteelBlue;
        encabezado.Style.Font.FontColor = XLColor.White;
        encabezado.Style.Alignment.Horizontal =
            XLAlignmentHorizontalValues.Center;

        // 6. LLENAR DATOS
        int fila = filaEncabezado + 1;

        foreach (var item in datos)
        {
            ws.Cell(fila, 1).Value = item.IdPedido;

            if (item.FechaEntrega.HasValue)
            {
                ws.Cell(fila, 2).Value =
                    item.FechaEntrega.Value.ToDateTime(TimeOnly.MinValue);

                ws.Cell(fila, 2).Style.DateFormat.Format =
                    "dd/MM/yyyy";
            }

            ws.Cell(fila, 3).Value = item.Cliente ?? "";

            ws.Cell(fila, 4).Value = item.Estado switch
            {
                0 => "Pendiente",
                1 => "Aprobado",
                2 => "Despacho",
                3 => "Cerrado",
                _ => "Desconocido"
            };

            ws.Cell(fila, 5).Value =
                item.Activo == true ? "Activo" : "Anulado";

            ws.Cell(fila, 6).Value = item.CodigoArticulo ?? "";

            ws.Cell(fila, 7).Value = item.DescripcionArticulo ?? "";

            ws.Cell(fila, 8).Value = item.Cantidad;

            ws.Cell(fila, 8).Style.NumberFormat.Format = "#,##0.00";

            fila++;
        }

        int ultimaFila = fila - 1;

        // 7. BORDES
        var rangoDatos = ws.Range(
            filaEncabezado, 1, ultimaFila, 8);

        rangoDatos.Style.Border.OutsideBorder =
            XLBorderStyleValues.Thin;

        rangoDatos.Style.Border.InsideBorder =
            XLBorderStyleValues.Thin;

        // 8. AUTOFILTRO
        rangoDatos.SetAutoFilter();

        // 9. CONGELAR ENCABEZADOS
        ws.SheetView.FreezeRows(filaEncabezado);

        // 10. AJUSTAR COLUMNAS
        ws.Columns(1, 8).AdjustToContents();

        // Evitar columnas excesivamente anchas
        ws.Column(3).Width = Math.Min(ws.Column(3).Width, 45);
        ws.Column(7).Width = Math.Min(ws.Column(7).Width, 55);

        // 11. GENERAR EXCEL
        using var stream = new MemoryStream();

        workbook.SaveAs(stream);

        return stream.ToArray();
    }


    public async Task<byte[]> ExportarFacturasExcelAsync(
        ReporteFacturaServicioFilterDto filtro)
    {
        // ==========================================
        // 1. OBTENER INFORMACIÓN
        // ==========================================

        var datos = await _repository
            .ObtenerReporteFacturasAsync(filtro);

        if (datos.Count == 0)
            return Array.Empty<byte>();

        var empresa = await ObtenerEmpresaAsync();

        using var workbook = new XLWorkbook();

        // ==========================================
        // 2. HOJA DE FACTURAS
        // ==========================================

        var ws = workbook.Worksheets.Add("Facturas");

        ws.Cell("A1").Value = empresa;
        ws.Cell("A2").Value = "REPORTE DE FACTURACIÓN DE SERVICIOS";
        ws.Cell("A3").Value =
            $"Rango: {filtro.FechaDesde:dd/MM/yyyy} al " +
            $"{filtro.FechaHasta:dd/MM/yyyy}";

        string estadoFiltro = filtro.Estado switch
        {
            "R" => "Registradas",
            "A" => "Anuladas",
            "C" => "Pagadas",
            "P" => "Pendientes",
            _ => "Todas"
        };

        ws.Cell("A4").Value =
            $"Estado: {estadoFiltro} | " +
            $"Factura: {filtro.NroFactura ?? "Todas"}";

        ws.Range("A1:I1").Merge();
        ws.Range("A2:I2").Merge();
        ws.Range("A3:I3").Merge();
        ws.Range("A4:I4").Merge();

        ws.Cell("A1").Style.Font.Bold = true;
        ws.Cell("A1").Style.Font.FontSize = 18;

        ws.Cell("A2").Style.Font.Bold = true;
        ws.Cell("A2").Style.Font.FontSize = 14;

        ws.Cell("A3").Style.Font.Italic = true;
        ws.Cell("A4").Style.Font.FontColor = XLColor.DimGray;

        // ==========================================
        // 3. ENCABEZADOS DE FACTURAS
        // ==========================================

        int filaEncabezado = 6;

        string[] columnasFactura =
        {
        "ID",
        "N.º Factura",
        "Fecha",
        "Moneda",
        "Importe Total",
        "Estado",
        "Estado Pago",
        "Servicios",
        "Observaciones"
    };

        for (int i = 0; i < columnasFactura.Length; i++)
        {
            ws.Cell(filaEncabezado, i + 1).Value =
                columnasFactura[i];
        }

        var encabezado = ws.Range(
            filaEncabezado, 1, filaEncabezado, 9);

        encabezado.Style.Font.Bold = true;
        encabezado.Style.Font.FontColor = XLColor.White;
        encabezado.Style.Fill.BackgroundColor =
            XLColor.SteelBlue;

        // ==========================================
        // 4. DATOS DE FACTURAS
        // ==========================================

        int fila = filaEncabezado + 1;

        foreach (var item in datos)
        {
            ws.Cell(fila, 1).Value = item.Id;
            ws.Cell(fila, 2).Value = item.NroFactura;

            ws.Cell(fila, 3).Value =
                item.FechaFactura.ToDateTime(TimeOnly.MinValue);

            ws.Cell(fila, 4).Value =
                item.Moneda.Trim() == "MN"
                    ? "Soles"
                    : "Dólares";

            ws.Cell(fila, 5).Value = item.ImporteTotal;

            ws.Cell(fila, 6).Value =
                item.Estado == "R" ? "Registrada" : "Anulada";

            ws.Cell(fila, 7).Value =
                item.Estado == "A"
                    ? "No aplica"
                    : item.EstadoPago?.Trim() == "C"
                        ? "Pagada"
                        : "Pendiente";

            ws.Cell(fila, 8).Value = item.Detalles.Count;

            ws.Cell(fila, 9).Value =
                item.Observaciones ?? "";

            fila++;
        }

        ws.Column(3).Style.DateFormat.Format =
            "dd/MM/yyyy";

        ws.Column(5).Style.NumberFormat.Format =
            "#,##0.00";

        var rangoFacturas = ws.Range(
            filaEncabezado, 1, fila - 1, 9);

        rangoFacturas.SetAutoFilter();

        rangoFacturas.Style.Border.OutsideBorder =
            XLBorderStyleValues.Thin;

        rangoFacturas.Style.Border.InsideBorder =
            XLBorderStyleValues.Thin;

        ws.SheetView.FreezeRows(filaEncabezado);

        ws.Columns().AdjustToContents();

        ws.Column(9).Width =
            Math.Min(ws.Column(9).Width, 50);

        // ==========================================
        // 5. HOJA DE DETALLE DE SERVICIOS
        // ==========================================

        var wsDetalle = workbook.Worksheets
            .Add("Detalle Servicios");

        wsDetalle.Cell("A1").Value = empresa;
        wsDetalle.Cell("A2").Value =
            "DETALLE DE SERVICIOS FACTURADOS";

        wsDetalle.Cell("A3").Value =
            $"Rango: {filtro.FechaDesde:dd/MM/yyyy} al " +
            $"{filtro.FechaHasta:dd/MM/yyyy}";

        wsDetalle.Range("A1:J1").Merge();
        wsDetalle.Range("A2:J2").Merge();
        wsDetalle.Range("A3:J3").Merge();

        wsDetalle.Cell("A1").Style.Font.Bold = true;
        wsDetalle.Cell("A1").Style.Font.FontSize = 18;

        wsDetalle.Cell("A2").Style.Font.Bold = true;
        wsDetalle.Cell("A2").Style.Font.FontSize = 14;

        int filaDetalleEncabezado = 5;

        string[] columnasDetalle =
        {
        "ID Factura",
        "N.º Factura",
        "Fecha",
        "Tipo Servicio",
        "ID Operación",
        "Moneda",
        "Importe Servicio",
        "Estado Factura",
        "Estado Pago",
        "ID Detalle"
    };

        for (int i = 0; i < columnasDetalle.Length; i++)
        {
            wsDetalle.Cell(filaDetalleEncabezado, i + 1)
                .Value = columnasDetalle[i];
        }

        var encabezadoDetalle = wsDetalle.Range(
            filaDetalleEncabezado, 1,
            filaDetalleEncabezado, 10);

        encabezadoDetalle.Style.Font.Bold = true;
        encabezadoDetalle.Style.Font.FontColor =
            XLColor.White;

        encabezadoDetalle.Style.Fill.BackgroundColor =
            XLColor.FromHtml("#548235");

        // ==========================================
        // 6. DATOS DE SERVICIOS
        // ==========================================

        int filaDetalle = filaDetalleEncabezado + 1;

        foreach (var factura in datos)
        {
            foreach (var detalle in factura.Detalles)
            {
                wsDetalle.Cell(filaDetalle, 1).Value =
                    factura.Id;

                wsDetalle.Cell(filaDetalle, 2).Value =
                    factura.NroFactura;

                wsDetalle.Cell(filaDetalle, 3).Value =
                    factura.FechaFactura.ToDateTime(
                        TimeOnly.MinValue);

                wsDetalle.Cell(filaDetalle, 4).Value =
                    detalle.CodOperacion switch
                    {
                        "GAR" => "Garantía",
                        "KAR" => "Kardex",
                        _ => detalle.CodOperacion
                    };

                wsDetalle.Cell(filaDetalle, 5).Value =
                    detalle.IdOperacion;

                wsDetalle.Cell(filaDetalle, 6).Value =
                    factura.Moneda.Trim() == "MN"
                        ? "Soles"
                        : "Dólares";

                // IMPORTE INDIVIDUAL DEL SERVICIO
                wsDetalle.Cell(filaDetalle, 7).Value =
                    detalle.ImporteServicio;

                wsDetalle.Cell(filaDetalle, 8).Value =
                    factura.Estado == "R"
                        ? "Registrada"
                        : "Anulada";

                wsDetalle.Cell(filaDetalle, 9).Value =
                    factura.Estado == "A"
                        ? "No aplica"
                        : factura.EstadoPago?.Trim() == "C"
                            ? "Pagada"
                            : "Pendiente";

                wsDetalle.Cell(filaDetalle, 10).Value =
                    detalle.Id;

                filaDetalle++;
            }
        }

        // ==========================================
        // 7. FORMATO DETALLES
        // ==========================================

        wsDetalle.Column(3).Style.DateFormat.Format =
            "dd/MM/yyyy";

        wsDetalle.Column(7).Style.NumberFormat.Format =
            "#,##0.00";

        var rangoDetalles = wsDetalle.Range(
            filaDetalleEncabezado, 1,
            Math.Max(filaDetalleEncabezado, filaDetalle - 1),
            10);

        rangoDetalles.SetAutoFilter();

        rangoDetalles.Style.Border.OutsideBorder =
            XLBorderStyleValues.Thin;

        rangoDetalles.Style.Border.InsideBorder =
            XLBorderStyleValues.Thin;

        wsDetalle.SheetView.FreezeRows(
            filaDetalleEncabezado);

        wsDetalle.Columns().AdjustToContents();

        // ==========================================
        // 8. GENERAR ARCHIVO
        // ==========================================

        using var stream = new MemoryStream();

        workbook.SaveAs(stream);

        return stream.ToArray();
    }


    public async Task<byte[]> ExportarFacturasDetalladoExcelAsync(
        ReporteFacturaServicioFilterDto filtro)
    {
        // ==========================================
        // 1. OBTENER DATOS DEL REPOSITORY
        // ==========================================

        var facturas = await _repository
            .ObtenerReporteFacturasDetalladoAsync(filtro);

        var servicios = facturas
            .SelectMany(f => f.Detalles.Select(d => new
            {
                Factura = f,
                Detalle = d
            }))
            .ToList();

        if (servicios.Count == 0)
            return Array.Empty<byte>();

        var empresa = await ObtenerEmpresaAsync();

        // ==========================================
        // 2. CREAR EXCEL
        // ==========================================

        using var workbook = new XLWorkbook();

        var ws = workbook.Worksheets.Add("Servicios Facturados");

        ws.Cell("A1").Value = empresa;
        ws.Cell("A2").Value =
            "REPORTE DETALLADO DE FACTURACIÓN DE SERVICIOS";

        ws.Cell("A3").Value =
            $"Rango: {filtro.FechaDesde:dd/MM/yyyy} al " +
            $"{filtro.FechaHasta:dd/MM/yyyy}";

        ws.Range("A1:K1").Merge();
        ws.Range("A2:K2").Merge();
        ws.Range("A3:K3").Merge();

        ws.Cell("A1").Style.Font.Bold = true;
        ws.Cell("A1").Style.Font.FontSize = 18;

        ws.Cell("A2").Style.Font.Bold = true;
        ws.Cell("A2").Style.Font.FontSize = 14;

        // ==========================================
        // 3. ENCABEZADOS
        // ==========================================

        int filaEncabezado = 5;

        string[] columnas =
        {
        "N.º Factura",
        "Fecha Factura",
        "Cliente",
        "Tipo Servicio",
        "ID Operación",
        "Referencia",
        "Descripción del Servicio",
        "Moneda",
        "Importe Servicio",
        "Estado Factura",
        "Estado Pago"
    };

        for (int i = 0; i < columnas.Length; i++)
        {
            ws.Cell(filaEncabezado, i + 1).Value = columnas[i];
        }

        var encabezado = ws.Range(
            filaEncabezado, 1,
            filaEncabezado, columnas.Length);

        encabezado.Style.Font.Bold = true;
        encabezado.Style.Font.FontColor = XLColor.White;
        encabezado.Style.Fill.BackgroundColor =
            XLColor.FromHtml("#1F4E78");

        encabezado.Style.Alignment.Horizontal =
            XLAlignmentHorizontalValues.Center;

        // ==========================================
        // 4. LLENAR DETALLES
        // ==========================================

        int fila = filaEncabezado + 1;

        foreach (var item in servicios)
        {
            var factura = item.Factura;
            var detalle = item.Detalle;

            ws.Cell(fila, 1).Value = factura.NroFactura;

            ws.Cell(fila, 2).Value =
                factura.FechaFactura.ToDateTime(TimeOnly.MinValue);

            ws.Cell(fila, 3).Value = detalle.Cliente ?? "";

            ws.Cell(fila, 4).Value =
                detalle.CodOperacion switch
                {
                    "GAR" => "Garantía",
                    "KAR" => "Kardex",
                    _ => detalle.CodOperacion
                };

            ws.Cell(fila, 5).Value = detalle.IdOperacion;
            ws.Cell(fila, 6).Value = detalle.Referencia ?? "";
            ws.Cell(fila, 7).Value =
                detalle.DescripcionServicio ?? "";

            ws.Cell(fila, 8).Value =
                factura.Moneda?.Trim() == "US" ? "US$" : "S/";

            ws.Cell(fila, 9).Value = detalle.ImporteServicio;

            ws.Cell(fila, 10).Value =
                factura.Estado == "R" ? "Registrada" : "Anulada";

            ws.Cell(fila, 11).Value =
                factura.Estado == "A"
                    ? "No aplica"
                    : factura.EstadoPago?.Trim() == "C"
                        ? "Pagada"
                        : "Pendiente";

            fila++;
        }

        // ==========================================
        // 5. FORMATOS
        // ==========================================

        ws.Column(2).Style.DateFormat.Format = "dd/MM/yyyy";
        ws.Column(9).Style.NumberFormat.Format = "#,##0.00";

        var rango = ws.Range(
            filaEncabezado, 1,
            fila - 1, columnas.Length);

        rango.SetAutoFilter();

        rango.Style.Border.OutsideBorder =
            XLBorderStyleValues.Thin;

        rango.Style.Border.InsideBorder =
            XLBorderStyleValues.Thin;

        ws.SheetView.FreezeRows(filaEncabezado);

        ws.Columns().AdjustToContents();

        ws.Column(3).Width = Math.Min(ws.Column(3).Width, 40);
        ws.Column(6).Width = Math.Min(ws.Column(6).Width, 40);
        ws.Column(7).Width = Math.Min(ws.Column(7).Width, 60);

        ws.Column(7).Style.Alignment.WrapText = true;

        // ==========================================
        // 6. GENERAR ARCHIVO
        // ==========================================

        using var stream = new MemoryStream();

        workbook.SaveAs(stream);

        return stream.ToArray();
    }


    public async Task<byte[]> ExportarSalidasServiciosExcelAsync(
        ReporteKardexFilterDto filtro)
    {
        // ==========================================
        // 1. CONSULTAR INFORMACIÓN
        // ==========================================

        var datos = await _repository
            .ObtenerReporteSalidasServiciosAsync(filtro);

        if (datos.Count == 0)
            return Array.Empty<byte>();

        var empresa = await ObtenerEmpresaAsync();

        using var workbook = new XLWorkbook();

        var ws = workbook.Worksheets
            .Add("Salidas Valorizadas");

        // ==========================================
        // 2. TÍTULOS
        // ==========================================

        ws.Cell("A1").Value = empresa;

        ws.Cell("A2").Value =
            "REPORTE DE SALIDAS - COSTO DE SERVICIOS";

        ws.Cell("A3").Value =
            $"Desde: {filtro.FechaDesde:dd/MM/yyyy} " +
            $"al {filtro.FechaHasta:dd/MM/yyyy}";

        ws.Cell("A4").Value =
            $"Generado: {DateTime.Now:dd/MM/yyyy HH:mm}";

        ws.Range("A1:I1").Merge();
        ws.Range("A2:I2").Merge();
        ws.Range("A3:I3").Merge();
        ws.Range("A4:I4").Merge();

        ws.Cell("A1").Style.Font.Bold = true;
        ws.Cell("A1").Style.Font.FontSize = 18;

        ws.Cell("A2").Style.Font.Bold = true;
        ws.Cell("A2").Style.Font.FontSize = 14;

        ws.Cell("A3").Style.Font.Italic = true;
        ws.Cell("A4").Style.Font.FontColor =
            XLColor.DimGray;

        // ==========================================
        // 3. ENCABEZADOS
        // ==========================================

        int filaEncabezado = 6;

        string[] columnas =
        {
        "ID Movimiento",
        "Fecha",
        "Cliente",
        "Serie Guía",
        "N.º Guía",
        "Motivo",
        "Costo Servicio",
        "Moneda",
        "N.º Factura"
    };

        for (int i = 0; i < columnas.Length; i++)
        {
            ws.Cell(filaEncabezado, i + 1).Value =
                columnas[i];
        }

        var encabezado = ws.Range(
            filaEncabezado, 1,
            filaEncabezado, columnas.Length);

        encabezado.Style.Font.Bold = true;
        encabezado.Style.Font.FontColor = XLColor.White;
        encabezado.Style.Fill.BackgroundColor =
            XLColor.FromHtml("#1F4E78");

        encabezado.Style.Alignment.Horizontal =
            XLAlignmentHorizontalValues.Center;

        // ==========================================
        // 4. LLENAR DATOS
        // ==========================================

        int fila = filaEncabezado + 1;

        foreach (var item in datos)
        {
            ws.Cell(fila, 1).Value =
                item.IdMovimiento;

            if (item.Fecha.HasValue)
            {
                ws.Cell(fila, 2).Value =
                    item.Fecha.Value.ToDateTime(
                        TimeOnly.MinValue);
            }

            ws.Cell(fila, 3).Value =
                item.Cliente ?? "";

            ws.Cell(fila, 4).Value =
                item.SerieGuia ?? "";

            ws.Cell(fila, 5).Value =
                item.NroGuia ?? "";

            ws.Cell(fila, 6).Value =
                item.Motivo ?? "";

            if (item.CostoServicio.HasValue)
            {
                ws.Cell(fila, 7).Value =
                    item.CostoServicio.Value;
            }

            ws.Cell(fila, 8).Value =
                item.Moneda?.Trim() == "US"
                    ? "US$"
                    : "S/";

            ws.Cell(fila, 9).Value =
                string.IsNullOrWhiteSpace(item.NroFactura)
                    ? "Sin factura"
                    : item.NroFactura;

            fila++;
        }

        // ==========================================
        // 5. FORMATOS
        // ==========================================

        ws.Column(2).Style.DateFormat.Format =
            "dd/MM/yyyy";

        ws.Column(7).Style.NumberFormat.Format =
            "#,##0.00";

        var rango = ws.Range(
            filaEncabezado, 1,
            fila - 1, columnas.Length);

        rango.SetAutoFilter();

        rango.Style.Border.OutsideBorder =
            XLBorderStyleValues.Thin;

        rango.Style.Border.InsideBorder =
            XLBorderStyleValues.Thin;

        ws.SheetView.FreezeRows(filaEncabezado);

        ws.Columns().AdjustToContents();

        ws.Column(3).Width =
            Math.Min(ws.Column(3).Width, 45);

        ws.Column(6).Width =
            Math.Min(ws.Column(6).Width, 40);

        // ==========================================
        // 6. GENERAR ARCHIVO
        // ==========================================

        using var stream = new MemoryStream();

        workbook.SaveAs(stream);

        return stream.ToArray();
    }

}