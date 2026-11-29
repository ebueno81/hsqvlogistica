
using Google.Apis.Auth.OAuth2;
using Google.Apis.Auth.OAuth2.Flows;
using Google.Apis.Auth.OAuth2.Requests;
using Google.Apis.Auth.OAuth2.Responses;
using Google.Apis.Drive.v3;
using Microsoft.Extensions.Options;

namespace HsqvLogistica.Integrations.GoogleDrive;

public class GoogleDriveOAuthService
    : IGoogleDriveOAuthService
{
    private readonly GoogleDriveOptions _options;

    public GoogleDriveOAuthService(
        IOptions<GoogleDriveOptions> options)
    {
        _options = options.Value;
    }

    private GoogleAuthorizationCodeFlow CrearFlujo()
    {
        if (string.IsNullOrWhiteSpace(_options.ClientId) ||
            string.IsNullOrWhiteSpace(_options.ClientSecret))
        {
            throw new InvalidOperationException(
                "Faltan ClientId o ClientSecret de Google Drive.");
        }

        return new GoogleAuthorizationCodeFlow(
            new GoogleAuthorizationCodeFlow.Initializer
            {
                ClientSecrets = new ClientSecrets
                {
                    ClientId = _options.ClientId,
                    ClientSecret = _options.ClientSecret
                },

                Scopes = new[]
                {
                    DriveService.Scope.DriveFile
                }
            });
    }


    public string CrearUrlAutorizacion(string state)
    {
        if (string.IsNullOrWhiteSpace(state))
        {
            throw new ArgumentException(
                "El estado OAuth es obligatorio.");
        }

        using var flujo = CrearFlujo();

        // Convertir al tipo específico de Google
        var request = flujo.CreateAuthorizationCodeRequest(
            _options.RedirectUri)
            as GoogleAuthorizationCodeRequestUrl;

        if (request == null)
        {
            throw new InvalidOperationException(
                "No se pudo generar la solicitud OAuth de Google.");
        }

        // Protección del flujo OAuth
        request.State = state;

        // Solicitar Refresh Token
        request.AccessType = "offline";

        // Solicitar consentimiento explícito
        request.Prompt = "consent";

        return request.Build().ToString();
    }


    public async Task<TokenResponse> IntercambiarCodigoAsync(
        string codigo,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(codigo))
            throw new ArgumentException(
                "El código de autorización es obligatorio.");

        using var flujo = CrearFlujo();

        return await flujo.ExchangeCodeForTokenAsync(
            "HSQV-Drive",
            codigo,
            _options.RedirectUri,
            cancellationToken);
    }
}
