
namespace HsqvLogistica.States
{
    public class FacturaServicioFiltroState : FiltroBaseState
    {
        public string? NroFactura { get; set; }

        public DateTime? FechaDesde { get; set; } =
            new DateTime(
                DateTime.Today.Year,
                DateTime.Today.Month,
                1);

        public DateTime? FechaHasta { get; set; } =
            DateTime.Today;

        public string Estado { get; set; } = "TOD";

        // La propiedad Pagina se hereda de FiltroBaseState.
    }
}
