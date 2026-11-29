using System;
using System.Collections.Generic;

namespace HsqvLogistica.Models.Entities.Store;

public partial class DocumentoAdjunto
{
    public int Id { get; set; }

    public string Proceso { get; set; } = null!;

    public int IdRegistro { get; set; }

    public string TipoDocumento { get; set; } = null!;

    public string NombreOriginal { get; set; } = null!;

    public string? NombreAlmacenado { get; set; }

    public string Extension { get; set; } = null!;

    public string TipoMime { get; set; } = null!;

    public long TamanoBytes { get; set; }

    public string Proveedor { get; set; } = null!;

    public string? IdArchivoExterno { get; set; }

    public string? RutaExterna { get; set; }

    public string Estado { get; set; } = null!;

    public int Orden { get; set; }

    public bool Activo { get; set; }

    public string UsuaCreacion { get; set; } = null!;

    public DateTime FechaCreacion { get; set; }

    public string? UsuaModifica { get; set; }

    public DateTime? FechaModifica { get; set; }
}
