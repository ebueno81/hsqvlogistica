namespace HsqvLogistica.Models.DTOs.Integraciones;

public class MarketingUsuarioVerificacionDto
{
    public bool Existe { get; set; }

    public int? IdUsuarioLogistica { get; set; }

    public bool VinculadoMarketing { get; set; }

    public bool RequiereConfirmacion { get; set; }

    public string Mensaje { get; set; } = "";
}
