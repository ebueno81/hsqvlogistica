
using HsqvLogistica.Models.DTOs.Documentos;

namespace HsqvLogistica.Services.Interfaces;

public interface IDocumentoAdjuntoService
{
    Task<List<DocumentoAdjuntoDto>> ListarAsync(
        string proceso,
        int idRegistro);
}
