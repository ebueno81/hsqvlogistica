
using System.ComponentModel.DataAnnotations;

namespace HsqvLogistica.Models.DTOs.Integraciones;

public class MarketingUsuarioSyncDto
{
    [Required]
    [StringLength(20)]
    public string Usuario { get; set; } = "";

    [Required]
    [StringLength(100)]
    public string Nombres { get; set; } = "";

    [EmailAddress]
    [StringLength(50)]
    public string? Correo { get; set; }

    // PERFIL ORIGINAL DE MARKETING
    [Required]
    [Range(0, 3)]
    public int? IdTipoMarketing { get; set; }

    public bool Activo { get; set; } = true;

    public bool AccesoLogistica { get; set; } = true;

    public bool ConfirmarVinculacion { get; set; }

    public int? IdUsuarioLogisticaConfirmado { get; set; }
}
