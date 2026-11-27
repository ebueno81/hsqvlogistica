using System;
using System.Collections.Generic;

namespace HsqvLogistica.Models.Entities.Store;

public partial class Almacen
{
    public int Id { get; set; }

    public string? Descripcion { get; set; }

    public bool? Activo { get; set; }
}
