
namespace HsqvLogistica.Models.DTOs.Facturacion;

public class FacturaServicioPagedResultDto
{
    public List<FacturaServicioDto> Items
    { get; set; } = new();

    public int TotalItems { get; set; }
}
