using System;
using System.Collections.Generic;

namespace HsqvLogistica.Models.Entities.Store;

public partial class PedidoDetalle
{
    public int Id { get; set; }

    public int? IdPedido { get; set; }

    public int? IdArticulo { get; set; }

    public decimal? Cantidad { get; set; }

    public decimal CantidadDevuelta { get; set; } = 0m;

    public decimal? PrecioMn { get; set; }

    public decimal? PrecioUs { get; set; }

    public bool? Activo { get; set; }

    public virtual Articulo? IdArticuloNavigation { get; set; }

    public virtual Pedido? IdPedidoNavigation { get; set; }
}
