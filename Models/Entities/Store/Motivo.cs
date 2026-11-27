using System;
using System.Collections.Generic;

namespace HsqvLogistica.Models.Entities.Store;

public partial class Motivo
{
    public int Id { get; set; }

    public string? Descripcion { get; set; }

    public string? TipoMov { get; set; }

    public bool? Activo { get; set; }

    public virtual ICollection<Movimiento> Movimientos { get; set; } = new List<Movimiento>();
}
