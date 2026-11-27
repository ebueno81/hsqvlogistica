using System;
using System.Collections.Generic;

namespace HsqvLogistica.Models.Entities.Store;

public partial class TipoUsuario
{
    public int Id { get; set; }

    public string? Descripcion { get; set; }

    public bool? Activo { get; set; }

    public virtual ICollection<Usuario> Usuarios { get; set; } = new List<Usuario>();
}
