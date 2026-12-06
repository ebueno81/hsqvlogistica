namespace HsqvLogistica.Models.Entities.Store;

public partial class Usuario
{
    public int Id { get; set; }

    public string? Usuario1 { get; set; }

    public string? Nombres { get; set; }

    public string? Correo { get; set; }

    public string? Clave { get; set; }

    public int? IdTipo { get; set; }

    public bool? Activo { get; set; }

    public int? IdUsuarioMarketing { get; set; }

    public DateTime? FechaSincronizacion { get; set; }

    public virtual TipoUsuario? IdTipoNavigation { get; set; }
}
