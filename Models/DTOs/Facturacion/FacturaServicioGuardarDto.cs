
namespace HsqvLogistica.Models.DTOs.Facturacion;

public class FacturaServicioGuardarDto
{
    public int Id { get; set; }

    public string NroFactura { get; set; } = string.Empty;

    public DateOnly FechaFactura { get; set; }

    // MN = Soles / US = Dólares
    public string Moneda { get; set; } = "MN";

    public string? Observaciones { get; set; }

    public List<FacturaServicioDetalleDto> Detalles
    { get; set; } = new();
}
