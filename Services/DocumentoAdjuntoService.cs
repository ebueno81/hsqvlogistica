using HsqvLogistica.Models.DTOs.Documentos;
using HsqvLogistica.Repositories.Interfaces;
using HsqvLogistica.Services.Interfaces;

namespace HsqvLogistica.Services;

public class DocumentoAdjuntoService
    : IDocumentoAdjuntoService
{
    private readonly IDocumentoAdjuntoRepository _repository;

    public DocumentoAdjuntoService(
        IDocumentoAdjuntoRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<DocumentoAdjuntoDto>> ListarAsync(
        string proceso,
        int idRegistro)
    {
        if (string.IsNullOrWhiteSpace(proceso))
            throw new ArgumentException(
                "El proceso es obligatorio.");

        if (idRegistro <= 0)
            throw new ArgumentException(
                "El identificador del registro no es válido.");

        proceso = proceso.Trim().ToUpperInvariant();

        if (proceso != "GARANTIA" &&
            proceso != "PEDIDO" &&
            proceso != "MOVIMIENTO" &&
            proceso != "FACTURA_SERVICIO")
        {
            throw new ArgumentException(
                "El proceso no está permitido.");
        }

        var documentos = await _repository.ListarAsync(
            proceso,
            idRegistro);

        return documentos.Select(x => new DocumentoAdjuntoDto
        {
            Id = x.Id,
            Proceso = x.Proceso,
            IdRegistro = x.IdRegistro,
            TipoDocumento = x.TipoDocumento,
            NombreOriginal = x.NombreOriginal,
            Extension = x.Extension,
            TipoMime = x.TipoMime,
            TamanoBytes = x.TamanoBytes,
            Proveedor = x.Proveedor,
            IdArchivoExterno = x.IdArchivoExterno,
            RutaExterna = x.RutaExterna,
            Estado = x.Estado,
            FechaCreacion = x.FechaCreacion
        }).ToList();
    }
}
