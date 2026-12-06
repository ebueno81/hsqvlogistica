namespace HsqvLogistica.Models.DTOs.Integraciones;

public class MarketingUsuarioSyncResultadoDto
{
    public bool Correcto { get; set; }

    // CREADO, ACTUALIZADO,
    // CONFLICTO o ACCESO_REVOCADO
    public string Estado { get; set; } = "";

    public int? IdUsuarioLogistica { get; set; }

    public string Mensaje { get; set; } = "";
}
