using System;
using System.Collections.Generic;

namespace HsqvLogistica.Models.Entities.Store;

public partial class Garantium
{
    public int Id { get; set; }

    public int IdCliente { get; set; }

    public string? Cliente { get; set; }

    public int IdEmpServ { get; set; }

    public string? EmpServ { get; set; }

    public DateOnly? FechaDespacho { get; set; }

    public DateOnly? FechaEntrega { get; set; }

    public string? NroSerie { get; set; }

    public string? NroGuia { get; set; }

    public string? NroOrden { get; set; }

    public decimal? CostoServicio { get; set; }

    public string? Moneda { get; set; }

    public bool Estado { get; set; }

    public string? Detalles { get; set; }

    public bool? Activo { get; set; }

    public string? UsuaCreacion { get; set; }

    public string? UsuaModifica { get; set; }

    public DateTime? FechaCreacion { get; set; }

    public DateTime? FechaModifica { get; set; }

    public virtual ICollection<GarantiaFacturaDetalle> GarantiaFacturaDetalles { get; set; } = new List<GarantiaFacturaDetalle>();
}
