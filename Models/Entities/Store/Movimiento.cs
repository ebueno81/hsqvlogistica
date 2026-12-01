using System;
using System.Collections.Generic;

namespace HsqvLogistica.Models.Entities.Store;

public partial class Movimiento
{
    public int Id { get; set; }

    public int? IdPedido { get; set; }

    public int? IdCliente { get; set; }

    public string? Cliente { get; set; }

    public int? IdAlmacen { get; set; }

    public int? IdMotivo { get; set; }

    public DateOnly? Fecha { get; set; }

    public string? SerieGuia { get; set; }

    public string? NroGuia { get; set; }

    public string? Detalles { get; set; }

    public bool? Activo { get; set; }

    public string? UsuaCreacion { get; set; }

    public string? UsuaModifica { get; set; }

    public DateTime? FechaCreacion { get; set; }

    public DateTime? FechaModifica { get; set; }

    public virtual Motivo? IdMotivoNavigation { get; set; }

    public decimal? CostoServicio { get; set; }

    public string Moneda { get; set; } = "MN";

    public string EstadoFacturacion { get; set; } = "P";


    public virtual ICollection<MovimientoDetalle> MovimientoDetalles { get; set; } = new List<MovimientoDetalle>();
}
