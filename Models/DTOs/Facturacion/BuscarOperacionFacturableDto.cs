namespace HsqvLogistica.Models.DTOs.Facturacion;

public class BuscarOperacionFacturableDto
{
    public string CodOperacion { get; set; } = "GAR";

    public string Moneda { get; set; } = "MN";

    public DateTime? FechaDesde { get; set; }

    public DateTime? FechaHasta { get; set; }

    public string? Codigo { get; set; }

    public int? IdFacturaActual { get; set; }
}
