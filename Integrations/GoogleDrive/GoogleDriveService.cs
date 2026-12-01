using Google.Apis.Auth.OAuth2;
using Google.Apis.Auth.OAuth2.Flows;
using Google.Apis.Auth.OAuth2.Responses;
using Google.Apis.Drive.v3;
using Google.Apis.Services;
using Google.Apis.Upload;
using Microsoft.Extensions.Options;
using GoogleDriveFile = Google.Apis.Drive.v3.Data.File;

namespace HsqvLogistica.Integrations.GoogleDrive;

public class GoogleDriveService : IGoogleDriveService
{
    private readonly GoogleDriveOptions _options;
    private readonly ILogger<GoogleDriveService> _logger;
    private readonly GoogleDriveTokenStore _tokenStore;

    private const string MimeCarpeta =
        "application/vnd.google-apps.folder";

    private static readonly string[] TiposPermitidos =
    {
        "image/jpeg",
        "image/png",
        "application/pdf"
    };

    private const int MaxDescargaBytes = 20 * 1024 * 1024;

    public GoogleDriveService(
        IOptions<GoogleDriveOptions> options,
        ILogger<GoogleDriveService> logger,
        GoogleDriveTokenStore tokenStore)
    {
        _options = options.Value;
        _logger = logger;
        _tokenStore = tokenStore;
    }

    // =========================================
    // CREAR CLIENTE GOOGLE DRIVE
    // =========================================
    private async Task<DriveService> CrearClienteAsync(
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(_options.ClientId) ||
            string.IsNullOrWhiteSpace(_options.ClientSecret))
        {
            throw new InvalidOperationException(
                "Faltan ClientId o ClientSecret de Google Drive.");
        }

        // El Refresh Token se obtiene del almacenamiento cifrado,
        // no de appsettings ni de GoogleDriveOptions.RefreshToken.
        var refreshToken = await _tokenStore.ObtenerAsync(cancellationToken);

        if (string.IsNullOrWhiteSpace(refreshToken))
        {
            throw new InvalidOperationException(
                "No se encontró el Refresh Token de Google Drive. " +
                "Completa primero la autorización OAuth.");
        }

        var flujo = new GoogleAuthorizationCodeFlow(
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

        var credencial = new UserCredential(
            flujo,
            "HSQV-Drive",
            new TokenResponse
            {
                RefreshToken = refreshToken
            });

        return new DriveService(
            new BaseClientService.Initializer
            {
                HttpClientInitializer = credencial,
                ApplicationName = _options.ApplicationName
            });
    }

    // =========================================
    // OBTENER O CREAR CARPETA
    // =========================================
    public async Task<string> ObtenerOCrearCarpetaAsync(
        string nombreCarpeta,
        string? idCarpetaPadre = null,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(nombreCarpeta) ||
            nombreCarpeta.Contains('/') ||
            nombreCarpeta.Contains('\\'))
        {
            throw new ArgumentException(
                "El nombre de la carpeta no es válido.");
        }

        using var drive = await CrearClienteAsync(cancellationToken);

        var padre = string.IsNullOrWhiteSpace(idCarpetaPadre)
            ? "root"
            : idCarpetaPadre;

        var nombreSeguro = nombreCarpeta
            .Replace("\\", "\\\\")
            .Replace("'", "\\'");

        var request = drive.Files.List();

        request.Q =
            $"name = '{nombreSeguro}' " +
            $"and mimeType = '{MimeCarpeta}' " +
            $"and '{padre}' in parents " +
            "and trashed = false";

        request.Fields = "nextPageToken,files(id,name)";
        request.PageSize = 100;

        var resultado =
            await request.ExecuteAsync(cancellationToken);

        var existente = resultado.Files?
            .FirstOrDefault();

        if (existente != null &&
            !string.IsNullOrEmpty(existente.Id))
        {
            return existente.Id;
        }

        var carpeta = new GoogleDriveFile
        {
            Name = nombreCarpeta,
            MimeType = MimeCarpeta,
            Parents = new List<string> { padre }
        };

        var crear = drive.Files.Create(carpeta);
        crear.Fields = "id,name";

        var nuevaCarpeta =
            await crear.ExecuteAsync(cancellationToken);

        if (string.IsNullOrWhiteSpace(nuevaCarpeta.Id))
            throw new Exception(
                "Google Drive no devolvió el ID de la carpeta.");

        _logger.LogInformation(
            "Carpeta creada en Google Drive: {Carpeta}",
            nombreCarpeta);

        return nuevaCarpeta.Id;
    }

    // =========================================
    // CARPETA POR PROCESO
    // =========================================
    public async Task<string> ObtenerCarpetaProcesoAsync(
        string proceso,
        int idRegistro,
        DateTime fechaCreacion,
        CancellationToken cancellationToken = default)
    {
        if (idRegistro <= 0)
            throw new ArgumentException(
                "El identificador no es válido.");

        proceso = proceso.Trim().ToUpperInvariant();

        if (proceso != "GARANTIA" &&
            proceso != "PEDIDO" &&
            proceso != "MOVIMIENTO" &&
            proceso != "FACTURA_SERVICIO")
        {
            throw new ArgumentException(
                "El proceso no está permitido.");
        }

        // Siempre partimos de la carpeta del sistema LOG.
        // Esta carpeta debe estar configurada previamente.
        if (string.IsNullOrWhiteSpace(_options.RootFolderId))
        {
            throw new InvalidOperationException(
                "Debe configurar GoogleDrive:RootFolderId " +
                "con el ID de la carpeta LOG.");
        }

        var idPadre = _options.RootFolderId;

        idPadre = await ObtenerOCrearCarpetaAsync(
            proceso,
            idPadre,
            cancellationToken);

        idPadre = await ObtenerOCrearCarpetaAsync(
            fechaCreacion.Year.ToString(),
            idPadre,
            cancellationToken);

        var nombreMes =
            fechaCreacion.ToString(
                "MMMM",
                System.Globalization.CultureInfo
                    .GetCultureInfo("es-PE"));

        nombreMes = char.ToUpperInvariant(nombreMes[0]) +
                    nombreMes[1..];

        var carpetaMes =
            $"{fechaCreacion.Month:00}-{nombreMes}";

        idPadre = await ObtenerOCrearCarpetaAsync(
            carpetaMes,
            idPadre,
            cancellationToken);

        var prefijo = proceso switch
        {
            "GARANTIA" => "GAR",
            "PEDIDO" => "PED",
            "MOVIMIENTO" => "MOV",
            "FACTURA_SERVICIO" => "FAC",
            _ => throw new InvalidOperationException(
                $"No existe prefijo para el proceso {proceso}.")
        };

        var carpetaRegistro = $"{prefijo}-{idRegistro}";

        return await ObtenerOCrearCarpetaAsync(
            carpetaRegistro,
            idPadre,
            cancellationToken);
    }

    // =========================================
    // SUBIR ARCHIVO
    // =========================================
    public async Task<GoogleDriveArchivoDto> SubirArchivoAsync(
        Stream contenido,
        string nombreArchivo,
        string tipoMime,
        string idCarpeta,
        CancellationToken cancellationToken = default)
    {
        if (contenido == null || !contenido.CanRead)
            throw new ArgumentException(
                "El contenido del archivo no es válido.");

        if (string.IsNullOrWhiteSpace(idCarpeta))
            throw new ArgumentException(
                "La carpeta de destino es obligatoria.");

        if (!TiposPermitidos.Contains(
            tipoMime,
            StringComparer.OrdinalIgnoreCase))
        {
            throw new ArgumentException(
                "El tipo de archivo no está permitido.");
        }

        var extension = Path.GetExtension(
            nombreArchivo).ToLowerInvariant();

        if (extension != ".jpg" &&
            extension != ".jpeg" &&
            extension != ".png" &&
            extension != ".pdf")
        {
            throw new ArgumentException(
                "La extensión del archivo no está permitida.");
        }

        // Nombre interno único para evitar sobrescrituras.
        var nombreDrive =
            $"{Guid.NewGuid():N}{extension}";

        using var drive = await CrearClienteAsync(cancellationToken);

        var metadata = new GoogleDriveFile
        {
            Name = nombreDrive,
            MimeType = tipoMime,
            Parents = new List<string>
            {
                idCarpeta
            }
        };

        var request = drive.Files.Create(
            metadata,
            contenido,
            tipoMime);

        request.Fields = "id,name,mimeType,parents";

        var progreso = await request.UploadAsync(
            cancellationToken);

        if (progreso.Status != UploadStatus.Completed)
        {
            throw new Exception(
                "No se pudo completar la subida a Google Drive.",
                progreso.Exception);
        }

        var archivo = request.ResponseBody;

        if (archivo == null ||
            string.IsNullOrWhiteSpace(archivo.Id))
        {
            throw new Exception(
                "Google Drive no devolvió el ID del archivo.");
        }

        _logger.LogInformation(
            "Archivo subido a Drive. Id: {IdArchivo}",
            archivo.Id);

        return new GoogleDriveArchivoDto
        {
            IdArchivo = archivo.Id,
            NombreArchivo = archivo.Name ?? nombreDrive,
            TipoMime = archivo.MimeType ?? tipoMime,
            IdCarpeta = idCarpeta
        };
    }

    // =========================================
    // CONSULTAR METADATOS
    // =========================================
    public async Task<GoogleDriveArchivoDto> ObtenerArchivoAsync(
        string idArchivo,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(idArchivo))
            throw new ArgumentException(
                "Debe indicar el ID del archivo.");

        using var drive = await CrearClienteAsync(cancellationToken);

        var request = drive.Files.Get(idArchivo);
        request.Fields = "id,name,mimeType,parents";

        var archivo =
            await request.ExecuteAsync(cancellationToken);

        return new GoogleDriveArchivoDto
        {
            IdArchivo = archivo.Id ?? "",
            NombreArchivo = archivo.Name ?? "",
            TipoMime = archivo.MimeType ?? "",
            IdCarpeta = archivo.Parents?.FirstOrDefault() ?? ""
        };
    }

    // =========================================
    // DESCARGAR ARCHIVO
    // =========================================
    public async Task<byte[]> DescargarArchivoAsync(
        string idArchivo,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(idArchivo))
            throw new ArgumentException(
                "Debe indicar el ID del archivo.");

        using var drive = await CrearClienteAsync(cancellationToken);

        // Verificar tamaño antes de descargar.
        var infoRequest = drive.Files.Get(idArchivo);
        infoRequest.Fields = "id,size,mimeType";

        var info = await infoRequest.ExecuteAsync(
            cancellationToken);

        if (!info.Size.HasValue ||
            info.Size.Value <= 0 ||
            info.Size.Value > MaxDescargaBytes)
        {
            throw new InvalidOperationException(
                "El tamaño del archivo no está permitido.");
        }

        if (!TiposPermitidos.Contains(
            info.MimeType ?? "",
            StringComparer.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException(
                "No se permite descargar este tipo de archivo.");
        }

        using var memoria = new MemoryStream();

        var request = drive.Files.Get(idArchivo);

        var resultado = await request.DownloadAsync(
            memoria,
            cancellationToken);

        if (resultado.Status !=
            Google.Apis.Download.DownloadStatus.Completed)
        {
            throw new Exception(
                "No se pudo descargar el archivo desde Drive.",
                resultado.Exception);
        }

        if (memoria.Length > MaxDescargaBytes)
        {
            throw new InvalidOperationException(
                "El archivo excede el tamaño permitido.");
        }

        return memoria.ToArray();
    }

    // =========================================
    // ELIMINAR ARCHIVO
    // =========================================
    public async Task EliminarArchivoAsync(
        string idArchivo,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(idArchivo))
            throw new ArgumentException(
                "Debe indicar el ID del archivo.");

        using var drive = await CrearClienteAsync(cancellationToken);

        await drive.Files.Delete(idArchivo)
            .ExecuteAsync(cancellationToken);

        _logger.LogInformation(
            "Archivo eliminado de Google Drive: {IdArchivo}",
            idArchivo);
    }
}
