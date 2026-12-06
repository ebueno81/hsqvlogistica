using HsqvLogistica.Models.DTOs.Integraciones;

namespace HsqvLogistica.Services.Interfaces;

public interface IUsuarioIntegracionService
{
    Task<MarketingUsuarioVerificacionDto> VerificarAsync(
        string usuario,
        CancellationToken cancellationToken = default);

    Task<MarketingUsuarioSyncResultadoDto> SincronizarAsync(
        int idUsuarioMarketing,
        MarketingUsuarioSyncDto dto,
        CancellationToken cancellationToken = default);
}
