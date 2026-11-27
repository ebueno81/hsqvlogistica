using System;
using System.Collections.Generic;

namespace HsqvLogistica.Models.Entities.Store;

public partial class GarantiaFacturaDetalle
{
    public int Id { get; set; }

    public int IdFactura { get; set; }

    public int IdGarantia { get; set; }

    public decimal ImporteServicio { get; set; }

    public bool Activo { get; set; }

    public int ClaveFacturacionActiva { get; set; }

    public virtual GarantiaFactura IdFacturaNavigation { get; set; } = null!;

    public virtual Garantium IdGarantiaNavigation { get; set; } = null!;
}
