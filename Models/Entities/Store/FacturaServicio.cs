
using System;
using System.Collections.Generic;

namespace HsqvLogistica.Models.Entities.Store
{
    public partial class FacturaServicio
    {
        public int Id { get; set; }

        public string NroFactura { get; set; } = null!;

        public DateOnly FechaFactura { get; set; }

        // MN = Soles / US = Dólares
        public string Moneda { get; set; } = "MN";

        public decimal ImporteTotal { get; set; }

        // Estado actual de la factura
        public string Estado { get; set; } = "R";

        public string EstadoPago { get; set; } = "P";

        public string? Observaciones { get; set; }

        // Auditoría
        public string UsuaCreacion { get; set; } = null!;

        public DateTime FechaCreacion { get; set; }

        public string? UsuaModifica { get; set; }

        public DateTime? FechaModifica { get; set; }

        // ==========================================
        // RELACIÓN: FACTURA -> DETALLES
        // ==========================================
        public virtual ICollection<FacturaServicioDetalle>
            FacturaServicioDetalles
        { get; set; }
                = new List<FacturaServicioDetalle>();
    }
}
