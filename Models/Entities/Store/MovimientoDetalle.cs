using System;
using System.Collections.Generic;

namespace HsqvLogistica.Models.Entities.Store;

public partial class MovimientoDetalle
{
    public int Id { get; set; }

    public int? IdMov { get; set; }

    public int? IdArticulo { get; set; }

    public decimal? PrecioMn { get; set; }

    public decimal? PrecioUs { get; set; }

    public decimal? Cantidad { get; set; }

    public bool? Activo { get; set; }

    public string? Observacion { get; set; }

    public virtual Articulo? IdArticuloNavigation { get; set; }

    public virtual Movimiento? IdMovNavigation { get; set; }
}
