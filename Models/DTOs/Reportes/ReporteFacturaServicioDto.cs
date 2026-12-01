
namespace HsqvLogistica.Models.DTOs.Reportes;

public class ReporteFacturaServicioDto
{
    public int Id { get; set; }

    public string NroFactura { get; set; } = "";

    public DateOnly FechaFactura { get; set; }

    public string Moneda { get; set; } = "MN";

    public decimal ImporteTotal { get; set; }

    public string Estado { get; set; } = "R";

    public string EstadoPago { get; set; } = "P";

    public string? Observaciones { get; set; }

    public List<ReporteFacturaServicioDetalleDto> Detalles
    { get; set; } = new();
}

// Esta clase puede estar en el mismo archivo.
public class ReporteFacturaServicioDetalleDto
{
    public int Id { get; set; }

    public string CodOperacion { get; set; } = "";

    public int IdOperacion { get; set; }

    public decimal ImporteServicio { get; set; }

    public bool Activo { get; set; }

    // Campos adicionales para el reporte detallado.
    public string? Cliente { get; set; }

    public string? Referencia { get; set; }

    public string? DescripcionServicio { get; set; }
}

