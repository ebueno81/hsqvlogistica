using HsqvLogistica.Models.DTOs.Facturacion;

namespace HsqvLogistica.Repositories.Interfaces;

public interface IFacturaServicioRepository
{
    Task<int> CreateAsync(
        FacturaServicioGuardarDto dto,
        string usuario);

    Task<FacturaServicioDto?> GetByIdAsync(int id);

    Task<FacturaServicioPagedResultDto> SearchAsync(
        FacturaServicioFilterDto filter,
        CancellationToken cancellationToken = default);

    Task<bool> UpdateAsync(
        FacturaServicioGuardarDto dto,
        string usuario);

    Task<bool> AnularAsync(
        int id,
        string usuario);

    Task<List<OperacionFacturableDto>> BuscarDisponiblesAsync(
    string moneda,
    string? texto,
    int? idFacturaActual = null);

    Task<List<OperacionFacturableDto>>
    BuscarOperacionesAsync(
        BuscarOperacionFacturableDto filtro);


    Task<bool> ActualizarEstadoPagoAsync(
        int idFactura,
        string estadoPago);

}
