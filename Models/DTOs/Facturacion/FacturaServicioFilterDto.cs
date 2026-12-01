
namespace HsqvLogistica.Models.DTOs.Facturacion;

public class FacturaServicioFilterDto
{
    public string? NroFactura { get; set; }

    public DateOnly? FechaDesde { get; set; }

    public DateOnly? FechaHasta { get; set; }

    // R = Registrada, A = Anulada
    // NULL = Todos
    public string? Estado { get; set; }

    // Página basada en cero, como MudTable
    public int Page { get; set; } = 0;

    public int PageSize { get; set; } = 10;
}
