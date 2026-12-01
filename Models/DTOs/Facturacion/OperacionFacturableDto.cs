
namespace HsqvLogistica.Models.DTOs.Facturacion;

public class OperacionFacturableDto
{
    public string CodOperacion { get; set; } = string.Empty;
    public int IdOperacion { get; set; }
    public string Descripcion { get; set; } = string.Empty;
    public decimal CostoServicio { get; set; }
    public string Moneda { get; set; } = "MN";

    public string Clave => $"{CodOperacion}-{IdOperacion}";
}
