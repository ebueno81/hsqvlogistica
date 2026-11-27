using System;
using System.Collections.Generic;

namespace HsqvLogistica.Models.Entities.Store;

public partial class Configuracion
{
    public int Id { get; set; }

    public string Codigo { get; set; } = null!;

    public string Descripcion { get; set; } = null!;

    public string Valor { get; set; } = null!;

    public bool Activo { get; set; }

    public string UsuaCreacion { get; set; } = null!;

    public DateTime FechaCreacion { get; set; }

    public string? UsuaModifica { get; set; }

    public DateTime? FechaModifica { get; set; }
}
