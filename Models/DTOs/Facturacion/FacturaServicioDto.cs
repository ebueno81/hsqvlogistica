
namespace HsqvLogistica.Models.DTOs.Facturacion;

public class FacturaServicioDto
{
    public int Id { get; set; }

    public string NroFactura { get; set; } = string.Empty;

    public DateOnly FechaFactura { get; set; }

    public string Moneda { get; set; } = "MN";

    public decimal ImporteTotal { get; set; }

    public string Estado { get; set; } = "R";

    public string? Observaciones { get; set; }

    public string UsuaCreacion { get; set; } = string.Empty;

    public DateTime FechaCreacion { get; set; }

    public string? UsuaModifica { get; set; }

    public DateTime? FechaModifica { get; set; }

    public string EstadoPago { get; set; } = "P";

    public List<FacturaServicioDetalleDto> Detalles
    { get; set; } = new();
}
