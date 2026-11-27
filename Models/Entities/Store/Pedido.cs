using System;
using System.Collections.Generic;

namespace HsqvLogistica.Models.Entities.Store;

public partial class Pedido
{
    public int Id { get; set; }

    public int? IdCliente { get; set; }

    public int? IdVendedor { get; set; }

    public DateOnly? FechaEntrega { get; set; }

    public string? Cliente { get; set; }

    public string? Detalles { get; set; }

    public string? Direccion { get; set; }

    public int? Estado { get; set; }

    public int? IdEmpServ { get; set; }

    public bool? Activo { get; set; }

    public string? UsuaCreacion { get; set; }

    public string? UsuaModifica { get; set; }

    public DateTime? FechaCreacion { get; set; }

    public DateTime? FechaModifica { get; set; }

    public virtual ICollection<PedidoDetalle> PedidoDetalles { get; set; } = new List<PedidoDetalle>();
}
