
using HsqvLogistica.Data;
using HsqvLogistica.Integrations.GoogleDrive;
using HsqvLogistica.Models.Entities.Store;
using Microsoft.EntityFrameworkCore;

namespace HsqvLogistica.Services;

public class DocumentoAdjuntoUploadService
{
    private const long MaxBytes = 10 * 1024 * 1024;

    private readonly IDbContextFactory<StoreDbContext> _factory;
    private readonly IGoogleDriveService _drive;
    private readonly ILogger<DocumentoAdjuntoUploadService> _logger;

    public DocumentoAdjuntoUploadService(
        IDbContextFactory<StoreDbContext> factory,
        IGoogleDriveService drive,
        ILogger<DocumentoAdjuntoUploadService> logger)
    {
        _factory = factory;
        _drive = drive;
        _logger = logger;
    }

    public async Task<int> SubirAsync(
        string proceso,
        int idRegistro,
        DateTime fechaCreacionRegistro,
        string tipoDocumento,
        string nombreOriginal,
        string tipoMime,
        Stream contenido,
        long tamanoBytes,
        string usuario,
        CancellationToken ct = default)
    {
        proceso = proceso?.Trim().ToUpperInvariant() ?? "";
        tipoDocumento = tipoDocumento?.Trim().ToUpperInvariant() ?? "";
        tipoMime = tipoMime?.Trim().ToLowerInvariant() ?? "";

        if (proceso != "GARANTIA")
            throw new ArgumentException(
                "Por ahora solo se admite GARANTIA.");

        if (idRegistro <= 0)
            throw new ArgumentException(
                "Debe guardar primero la garantía.");

        if (fechaCreacionRegistro == default)
            throw new ArgumentException(
                "Debe indicar la fecha de creación de la garantía.");

        var tipos = new[]
        {
            "GUIA", "FACTURA", "CARGO", "FOTO", "OTRO"
        };

        if (!tipos.Contains(tipoDocumento))
            throw new ArgumentException(
                "Tipo de documento no permitido.");

        if (tamanoBytes <= 0 || tamanoBytes > MaxBytes)
            throw new ArgumentException(
                "El archivo debe tener como máximo 10 MB.");

        var extension = Path.GetExtension(nombreOriginal)
            .ToLowerInvariant();

        var mimeEsperado = extension switch
        {
            ".jpg" or ".jpeg" => "image/jpeg",
            ".png" => "image/png",
            ".pdf" => "application/pdf",
            _ => throw new ArgumentException(
                "Solo se permiten JPG, PNG y PDF.")
        };

        if (tipoMime != mimeEsperado)
            throw new ArgumentException(
                "El tipo MIME no coincide con la extensión.");

        await using var db = await _factory
            .CreateDbContextAsync(ct);

        // Confirmar que la garantía existe.
        var existe = await db.Set<Garantium>()
            .AsNoTracking()
            .AnyAsync(x => x.Id == idRegistro, ct);

        if (!existe)
            throw new InvalidOperationException(
                "La garantía no existe.");

        // Copia controlada para validar la firma del archivo.
        using var memoria = new MemoryStream();

        await contenido.CopyToAsync(memoria, ct);

        if (memoria.Length != tamanoBytes ||
            memoria.Length > MaxBytes)
        {
            throw new InvalidOperationException(
                "El tamaño del archivo no coincide.");
        }

        var bytes = memoria.ToArray();

        bool archivoValido = mimeEsperado switch
        {
            "application/pdf" =>
                bytes.Length >= 5 &&
                bytes[0] == 0x25 &&
                bytes[1] == 0x50 &&
                bytes[2] == 0x44 &&
                bytes[3] == 0x46 &&
                bytes[4] == 0x2D,

            "image/png" =>
                bytes.Length >= 8 &&
                bytes.AsSpan(0, 8).SequenceEqual(
                    new byte[] {
                        137, 80, 78, 71, 13, 10, 26, 10
                    }),

            "image/jpeg" =>
                bytes.Length >= 4 &&
                bytes[0] == 0xFF &&
                bytes[1] == 0xD8 &&
                bytes[^2] == 0xFF &&
                bytes[^1] == 0xD9,

            _ => false
        };

        if (!archivoValido)
            throw new InvalidOperationException(
                "El contenido no corresponde al formato indicado.");

        memoria.Position = 0;

        // Crear carpeta GARANTIA/AÑO/MES/GAR-ID.
        var idCarpeta = await _drive.ObtenerCarpetaProcesoAsync(
            proceso,
            idRegistro,
            fechaCreacionRegistro,
            ct);

        // Subir primero a Drive.
        var archivoDrive = await _drive.SubirArchivoAsync(
            memoria,
            nombreOriginal,
            mimeEsperado,
            idCarpeta,
            ct);

        try
        {
            var entidad = new DocumentoAdjunto
            {
                Proceso = proceso,
                IdRegistro = idRegistro,
                TipoDocumento = tipoDocumento,
                NombreOriginal = Path.GetFileName(nombreOriginal),
                NombreAlmacenado = archivoDrive.NombreArchivo,
                Extension = extension,
                TipoMime = mimeEsperado,
                TamanoBytes = tamanoBytes,
                Proveedor = "GOOGLE_DRIVE",
                IdArchivoExterno = archivoDrive.IdArchivo,
                RutaExterna = idCarpeta,
                Estado = "C",
                Orden = 0,
                Activo = true,
                UsuaCreacion = usuario,
                FechaCreacion = DateTime.Now
            };

            db.Set<DocumentoAdjunto>().Add(entidad);
            await db.SaveChangesAsync(ct);

            return entidad.Id;
        }
        catch
        {
            // Compensar si SQL falla después de subir a Drive.
            try
            {
                await _drive.EliminarArchivoAsync(
                    archivoDrive.IdArchivo,
                    CancellationToken.None);
            }
            catch (Exception limpiezaEx)
            {
                _logger.LogError(
                    limpiezaEx,
                    "No se pudo compensar la subida a Drive. " +
                    "Archivo externo: {IdArchivo}",
                    archivoDrive.IdArchivo);
            }

            throw;
        }
    }
}
