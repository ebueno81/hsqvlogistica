namespace HsqvLogistica.Models.DTOs.Documentos;

public class DocumentoAdjuntoDto
{
    public int Id { get; set; }

    public string Proceso { get; set; } = "";

    public int IdRegistro { get; set; }

    public string TipoDocumento { get; set; } = "";

    public string NombreOriginal { get; set; } = "";

    public string Extension { get; set; } = "";

    public string TipoMime { get; set; } = "";

    public long TamanoBytes { get; set; }

    public string Proveedor { get; set; } = "";

    public string? IdArchivoExterno { get; set; }

    public string? RutaExterna { get; set; }

    public string Estado { get; set; } = "";

    public DateTime FechaCreacion { get; set; }
}
