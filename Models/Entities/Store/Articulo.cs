using System;
using System.Collections.Generic;

namespace HsqvLogistica.Models.Entities.Store;

public partial class Articulo
{
    public int Id { get; set; }

    public string? Codigo { get; set; }

    public int? IdLinea { get; set; }

    public string? Descripcion { get; set; }

    public decimal? Stock { get; set; }

    public decimal? StockFijo { get; set; }

    public decimal? PrecioMn { get; set; }

    public decimal? PrecioUs { get; set; }

    public string? Detalles { get; set; }

    public string? RutaImagen { get; set; }

    public bool? Activo { get; set; }

    public string? UsuaCreacion { get; set; }

    public string? UsuaModifica { get; set; }

    public DateTime? FechaCreacion { get; set; }

    public DateTime? FechaModifica { get; set; }

    public virtual ICollection<GarantiaDetalle> GarantiaDetalles { get; set; } = new List<GarantiaDetalle>();

    public virtual Linea? IdLineaNavigation { get; set; }

    public virtual ICollection<MovimientoDetalle> MovimientoDetalles { get; set; } = new List<MovimientoDetalle>();

    public virtual ICollection<PedidoDetalle> PedidoDetalles { get; set; } = new List<PedidoDetalle>();
}
