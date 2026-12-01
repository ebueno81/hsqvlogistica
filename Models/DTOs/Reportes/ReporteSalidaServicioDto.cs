
namespace HsqvLogistica.Models.DTOs.Reportes;

public class ReporteSalidaServicioDto
{
    public int IdMovimiento { get; set; }

    public DateOnly? Fecha { get; set; }

    public string? Cliente { get; set; }

    public string? SerieGuia { get; set; }

    public string? NroGuia { get; set; }

    public string? Motivo { get; set; }

    public decimal? CostoServicio { get; set; }

    public string? Moneda { get; set; }

    public string? NroFactura { get; set; }
}
