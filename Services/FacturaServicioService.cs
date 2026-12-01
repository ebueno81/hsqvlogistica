using HsqvLogistica.Models.DTOs.Facturacion;
using HsqvLogistica.Repositories.Interfaces;
using HsqvLogistica.Services.Interfaces;

namespace HsqvLogistica.Services;

public class FacturaServicioService : IFacturaServicioService
{
    private readonly IFacturaServicioRepository _repository;

    public FacturaServicioService(
        IFacturaServicioRepository repository)
    {
        _repository = repository;
    }

    // ==========================================
    // REGISTRAR
    // ==========================================
    public async Task<int> CreateAsync(
        FacturaServicioGuardarDto dto,
        string usuario)
    {
        ArgumentNullException.ThrowIfNull(dto);

        return await _repository.CreateAsync(dto, usuario);
    }

    // ==========================================
    // BUSCAR POR ID
    // ==========================================
    public async Task<FacturaServicioDto?> GetByIdAsync(int id)
    {
        if (id <= 0)
            return null;

        return await _repository.GetByIdAsync(id);
    }

    // ==========================================
    // LISTADO
    // ==========================================
    public async Task<FacturaServicioPagedResultDto> SearchAsync(
        FacturaServicioFilterDto filter,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(filter);

        return await _repository.SearchAsync(
            filter, cancellationToken);
    }

    // ==========================================
    // EDITAR
    // ==========================================
    public async Task<bool> UpdateAsync(
        FacturaServicioGuardarDto dto,
        string usuario)
    {
        ArgumentNullException.ThrowIfNull(dto);

        if (dto.Id <= 0)
        {
            throw new InvalidOperationException(
                "Debe indicar la factura que desea modificar.");
        }

        return await _repository.UpdateAsync(dto, usuario);
    }

    // ==========================================
    // ANULAR
    // ==========================================
    public async Task<bool> AnularAsync(
        int id,
        string usuario)
    {
        if (id <= 0)
        {
            throw new InvalidOperationException(
                "El identificador de la factura no es válido.");
        }

        return await _repository.AnularAsync(id, usuario);
    }

    public Task<List<OperacionFacturableDto>>
    BuscarDisponiblesAsync(
        string moneda,
        string? texto,
        int? idFacturaActual = null)
    {
        return _repository.BuscarDisponiblesAsync(
            moneda, texto, idFacturaActual);
    }

    public Task<List<OperacionFacturableDto>>
    BuscarOperacionesAsync(
        BuscarOperacionFacturableDto filtro)
    {
        return _repository.BuscarOperacionesAsync(filtro);
    }


    public async Task<bool> ActualizarEstadoPagoAsync(
        int idFactura,
        string estadoPago)
    {
        // ==========================================
        // 1. VALIDAR FACTURA
        // ==========================================

        if (idFactura <= 0)
        {
            throw new ArgumentException(
                "Debe seleccionar una factura válida.");
        }

        // ==========================================
        // 2. VALIDAR ESTADO DE PAGO
        // ==========================================

        estadoPago = estadoPago?.Trim().ToUpperInvariant()
            ?? string.Empty;

        if (estadoPago != "P" && estadoPago != "C")
        {
            throw new ArgumentException(
                "El estado de pago no es válido.");
        }

        // ==========================================
        // 3. ACTUALIZAR EN REPOSITORIO
        // ==========================================

        return await _repository.ActualizarEstadoPagoAsync(
            idFactura,
            estadoPago);
    }

}
