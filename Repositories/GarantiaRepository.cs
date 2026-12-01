
using HsqvLogistica.Data;
using HsqvLogistica.Models.Entities.Store;
using HsqvLogistica.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace HsqvLogistica.Repositories;

public class GarantiaRepository : IGarantiaRepository
{
    private readonly StoreDbContext _context;

    public GarantiaRepository(StoreDbContext context)
    {
        _context = context;
    }

    // ==========================================
    // OBTENER GARANTIA POR ID
    // ==========================================
    public async Task<Garantium?> GetByIdAsync(int id)
    {
        return await _context.Garantia
            .AsNoTracking()
            .FirstOrDefaultAsync(g => g.Id == id);
    }

    // ==========================================
    // LISTADO Y BUSQUEDA PAGINADA
    // ==========================================
    public async Task<(List<Garantium>, int)> SearchAsync(
        string? cliente,
        bool? estado,
        DateOnly? fechaDesde,
        DateOnly? fechaHasta,
        int page,
        int pageSize)
    {
        var query = _context.Garantia
            .AsNoTracking()
            .AsQueryable();

        // FILTRO POR CLIENTE
        if (!string.IsNullOrWhiteSpace(cliente))
        {
            query = query.Where(g =>
                g.Cliente != null &&
                g.Cliente.Contains(cliente));
        }

        // FILTRO POR ESTADO
        if (estado.HasValue)
        {
            query = query.Where(g =>
                g.Estado == estado.Value);
        }

        // FILTRO POR FECHA DE DESPACHO
        if (fechaDesde.HasValue)
        {
            query = query.Where(g =>
                g.FechaDespacho >= fechaDesde.Value);
        }

        if (fechaHasta.HasValue)
        {
            query = query.Where(g =>
                g.FechaDespacho <= fechaHasta.Value);
        }

        // TOTAL DE REGISTROS
        var total = await query.CountAsync();

        // CONTROL DE PAGINACION
        page = Math.Max(0, page);
        pageSize = pageSize > 0 ? pageSize : 10;

        var items = await query
            .OrderByDescending(g => g.Id)
            .Skip(page * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return (items, total);
    }


    // ==========================================
    // REGISTRAR GARANTIA
    // ==========================================
    public async Task AddAsync(Garantium entity)
    {
        await _context.Garantia.AddAsync(entity);
    }

    // ==========================================
    // GUARDAR CAMBIOS
    // ==========================================
    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }

    // ==========================================
    // ACTUALIZAR GARANTIA
    // ==========================================
    public async Task UpdateAsync(Garantium entity)
    {
        _context.Garantia.Update(entity);

        await _context.SaveChangesAsync();
    }


    public async Task<Dictionary<int, (int IdFactura, string NroFactura)>>
        ObtenerFacturasPorGarantiasAsync(List<int> idsGarantias)
    {
        if (idsGarantias == null || idsGarantias.Count == 0)
            return new();

        var facturas = await _context.FacturaServicioDetalles
            .AsNoTracking()
            .Where(d =>
                d.CodOperacion == "GAR" &&
                idsGarantias.Contains(d.IdOperacion) &&
                d.Activo &&
                d.IdFacturaNavigation.Estado == "R")
            .Select(d => new
            {
                d.IdOperacion,
                d.IdFactura,
                d.IdFacturaNavigation.NroFactura
            })
            .ToListAsync();

        return facturas
            .GroupBy(x => x.IdOperacion)
            .ToDictionary(
                grupo => grupo.Key,
                grupo =>
                {
                    var factura = grupo
                        .OrderByDescending(x => x.IdFactura)
                        .First();

                    return (
                        factura.IdFactura,
                        factura.NroFactura
                    );
                });
    }

    // ==========================================
    // OBTENER GARANTIA PARA ACTUALIZACION
    // ==========================================
    public async Task<Garantium?> GetByIdForUpdateAsync(int id)
    {
        return await _context.Garantia
            .AsTracking()
            .FirstOrDefaultAsync(g => g.Id == id);
    }

}
