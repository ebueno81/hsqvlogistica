
namespace HsqvLogistica.Integrations.GoogleDrive;

public class GoogleDriveOptions
{
    public string ApplicationName { get; set; }
        = "HSQV Documentos";

    public string ClientId { get; set; } = "";

    public string ClientSecret { get; set; } = "";

    public string RefreshToken { get; set; } = "";

    public string RedirectUri { get; set; }
        = "https://logistica.somee.com/google-drive/oauth/callback";

    // Carpeta general compartida
    public string CarpetaRaiz { get; set; }
        = "ServiciosHosting/HSQV";

    // Carpeta exclusiva de Logística
    public string CarpetaSistema { get; set; }
        = "LOG";

    // ID real de la carpeta LOG en Google Drive
    public string RootFolderId { get; set; } = "";
}
