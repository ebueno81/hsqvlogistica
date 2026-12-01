using HsqvLogistica.Models.DTOs.Garantia;

namespace HsqvLogistica.Models.DTOs.Garantias;

public class GarantiaCreateDto
{
    public int IdCliente { get; set; }
    public int? IdEmpServ { get; set; }

    public DateOnly? FechaDespacho { get; set; }
    = DateOnly.FromDateTime(DateTime.Today);

    public DateOnly? FechaEntrega { get; set; }
        = DateOnly.FromDateTime(DateTime.Today);

    public string? NroSerie { get; set; }
    public string? NroGuia { get; set; }
    public string? Cliente { get; set; }
    public string? EmpServ { get; set; }

    public string? Detalles { get; set; }


    public string? NroOrden { get; set; }

    public decimal? CostoServicio { get; set; }

    public string Moneda { get; set; } = "MN";


    public string UsuaCreacion { get; set; } = string.Empty;

    public DateTime FechaCreacion { get; set; } = DateTime.Now;
}
