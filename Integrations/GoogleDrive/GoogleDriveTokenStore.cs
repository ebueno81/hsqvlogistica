
using Microsoft.AspNetCore.DataProtection;

namespace HsqvLogistica.Integrations.GoogleDrive;

public class GoogleDriveTokenStore
{
    private readonly IDataProtector _protector;
    private readonly string _rutaArchivo;
    private readonly ILogger<GoogleDriveTokenStore> _logger;

    public GoogleDriveTokenStore(
        IDataProtectionProvider provider,
        IConfiguration configuration,
        ILogger<GoogleDriveTokenStore> logger)
    {
        _logger = logger;

        _protector = provider.CreateProtector(
            "HSQV.GoogleDrive.RefreshToken.v1");

        var carpeta = configuration[
            "GoogleDrive:PrivateStoragePath"];

        if (string.IsNullOrWhiteSpace(carpeta))
        {
            throw new InvalidOperationException(
                "Falta configurar GoogleDrive:PrivateStoragePath.");
        }

        if (!Path.IsPathFullyQualified(carpeta))
        {
            throw new InvalidOperationException(
                "GoogleDrive:PrivateStoragePath debe ser " +
                "una ruta absoluta.");
        }

        _rutaArchivo = Path.Combine(
            carpeta,
            "google-drive-token.dat");
    }

    // ==========================================
    // GUARDAR REFRESH TOKEN CIFRADO
    // ==========================================
    public async Task GuardarAsync(
        string refreshToken,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(refreshToken))
        {
            throw new ArgumentException(
                "Google no devolvió un Refresh Token.",
                nameof(refreshToken));
        }

        var carpeta = Path.GetDirectoryName(_rutaArchivo)!;

        Directory.CreateDirectory(carpeta);

        var contenidoProtegido =
            _protector.Protect(refreshToken);

        var temporal = _rutaArchivo + "." +
                       Guid.NewGuid().ToString("N") + ".tmp";

        try
        {
            await File.WriteAllTextAsync(
                temporal,
                contenidoProtegido,
                cancellationToken);

            File.Move(
                temporal,
                _rutaArchivo,
                overwrite: true);

            _logger.LogInformation(
                "Refresh Token de Google Drive almacenado correctamente.");
        }
        finally
        {
            if (File.Exists(temporal))
            {
                File.Delete(temporal);
            }
        }
    }

    // ==========================================
    // OBTENER REFRESH TOKEN DESCIFRADO
    // ==========================================
    public async Task<string?> ObtenerAsync(
        CancellationToken cancellationToken = default)
    {
        if (!File.Exists(_rutaArchivo))
        {
            _logger.LogWarning(
                "Todavía no existe un Refresh Token " +
                "configurado para Google Drive.");

            return null;
        }

        try
        {
            var contenido = await File.ReadAllTextAsync(
                _rutaArchivo,
                cancellationToken);

            return _protector.Unprotect(contenido);
        }
        catch (System.Security.Cryptography.CryptographicException ex)
        {
            _logger.LogError(
                ex,
                "No se pudo descifrar el Refresh Token " +
                "de Google Drive.");

            throw new InvalidOperationException(
                "No se pudo recuperar la autorización de Google Drive. " +
                "Verifica las claves de Data Protection.",
                ex);
        }
    }
}
