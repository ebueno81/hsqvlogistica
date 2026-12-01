
namespace HsqvLogistica.Models.DTOs.Facturacion;

public class FacturaServicioDetalleDto
{
    public int Id { get; set; }

    // GAR = Garantía
    // KAR = Movimiento Kardex
    public string CodOperacion { get; set; } = string.Empty;

    public int IdOperacion { get; set; }

    public decimal ImporteServicio { get; set; }

    public bool Activo { get; set; } = true;
}
