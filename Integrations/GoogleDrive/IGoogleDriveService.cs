
namespace HsqvLogistica.Integrations.GoogleDrive;

public interface IGoogleDriveService
{
    // Crear o recuperar una carpeta.
    Task<string> ObtenerOCrearCarpetaAsync(
        string nombreCarpeta,
        string? idCarpetaPadre = null,
        CancellationToken cancellationToken = default);

    // Crear la estructura del proceso.
    Task<string> ObtenerCarpetaProcesoAsync(
        string proceso,
        int idRegistro,
        DateTime fechaCreacion,
        CancellationToken cancellationToken = default);

    // Subir archivo a una carpeta.
    Task<GoogleDriveArchivoDto> SubirArchivoAsync(
        Stream contenido,
        string nombreArchivo,
        string tipoMime,
        string idCarpeta,
        CancellationToken cancellationToken = default);

    // Descargar el contenido de un archivo.
    Task<byte[]> DescargarArchivoAsync(
        string idArchivo,
        CancellationToken cancellationToken = default);

    // Consultar metadatos.
    Task<GoogleDriveArchivoDto> ObtenerArchivoAsync(
        string idArchivo,
        CancellationToken cancellationToken = default);

    // Eliminar un archivo de Drive.
    Task EliminarArchivoAsync(
        string idArchivo,
        CancellationToken cancellationToken = default);
}
