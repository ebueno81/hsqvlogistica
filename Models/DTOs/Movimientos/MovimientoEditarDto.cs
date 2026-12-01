
namespace HsqvLogistica.Models.DTOs.Movimientos;

public class MovimientoEditarDto
{
    public int Id { get; set; }

    public string? SerieGuia { get; set; }

    public string? NroGuia { get; set; }

    public string? Observacion { get; set; }

    public decimal? CostoServicio { get; set; }

    public string Moneda { get; set; } = "MN";

}
