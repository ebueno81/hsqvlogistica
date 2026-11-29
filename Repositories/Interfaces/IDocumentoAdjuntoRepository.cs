
using HsqvLogistica.Models.Entities.Store;

namespace HsqvLogistica.Repositories.Interfaces;

public interface IDocumentoAdjuntoRepository
{
    Task<List<DocumentoAdjunto>> ListarAsync(
        string proceso,
        int idRegistro);
}
