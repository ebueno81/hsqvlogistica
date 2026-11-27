using System;
using System.Collections.Generic;

namespace HsqvLogistica.Models.Entities.Store;

public partial class GarantiaDetalle
{
    public int Id { get; set; }

    public int IdGarantia { get; set; }

    public int IdArticulo { get; set; }

    public decimal? Cantidad { get; set; }

    public string? Detalles { get; set; }

    public bool? Activo { get; set; }

    public virtual Articulo IdArticuloNavigation { get; set; } = null!;
}
