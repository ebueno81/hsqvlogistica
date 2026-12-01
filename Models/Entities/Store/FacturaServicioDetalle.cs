namespace HsqvLogistica.Models.Entities.Store;

public partial class FacturaServicioDetalle
{
    public int Id { get; set; }

    public int IdFactura { get; set; }

    public string CodOperacion { get; set; } = null!;

    public int IdOperacion { get; set; }

    public decimal ImporteServicio { get; set; }

    public bool Activo { get; set; }

    public virtual FacturaServicio IdFacturaNavigation
    { get; set; } = null!;
}
