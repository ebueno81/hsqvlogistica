using HsqvLogistica.Data;
using HsqvLogistica.Models.Entities.Store;
using HsqvLogistica.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace HsqvLogistica.Repositories;

public class DocumentoAdjuntoRepository
    : IDocumentoAdjuntoRepository
{
    private readonly StoreDbContext _context;

    public DocumentoAdjuntoRepository(
        StoreDbContext context)
    {
        _context = context;
    }

    public async Task<List<DocumentoAdjunto>> ListarAsync(
        string proceso,
        int idRegistro)
    {
        return await _context.Set<DocumentoAdjunto>()
            .AsNoTracking()
            .Where(x =>
                x.Proceso == proceso &&
                x.IdRegistro == idRegistro &&
                x.Activo == true &&
                x.Estado == "C")
            .OrderBy(x => x.Orden)
            .ThenBy(x => x.Id)
            .ToListAsync();
    }
}
