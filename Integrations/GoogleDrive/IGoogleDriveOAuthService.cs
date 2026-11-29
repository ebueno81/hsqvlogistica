using Google.Apis.Auth.OAuth2.Responses;

namespace HsqvLogistica.Integrations.GoogleDrive;

public interface IGoogleDriveOAuthService
{
    string CrearUrlAutorizacion(string state);

    Task<TokenResponse> IntercambiarCodigoAsync(
        string codigo,
        CancellationToken cancellationToken = default);
}
