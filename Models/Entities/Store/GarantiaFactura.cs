using System;
using System.Collections.Generic;

namespace HsqvLogistica.Models.Entities.Store;

public partial class GarantiaFactura
{
    public int Id { get; set; }

    public string NroFactura { get; set; } = null!;

    public DateOnly FechaFactura { get; set; }

    public string Moneda { get; set; } = null!;

    public decimal ImporteTotal { get; set; }

    public string Estado { get; set; } = null!;

    public string? Observaciones { get; set; }

    public string UsuaCreacion { get; set; } = null!;

    public DateTime FechaCreacion { get; set; }

    public string? UsuaModifica { get; set; }

    public DateTime? FechaModifica { get; set; }

    public virtual ICollection<GarantiaFacturaDetalle> GarantiaFacturaDetalles { get; set; } = new List<GarantiaFacturaDetalle>();
}
