namespace HsqvLogistica.Models.DTOs.Reportes;

public class ReporteFacturaServicioFilterDto
{
    public DateOnly FechaDesde { get; set; }

    public DateOnly FechaHasta { get; set; }

    public string Estado { get; set; } = "TOD";

    public string? NroFactura { get; set; }
}
