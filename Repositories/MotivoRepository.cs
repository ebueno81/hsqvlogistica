
using HsqvLogistica.Data;
using HsqvLogistica.Models.Entities.Store;
using HsqvLogistica.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace HsqvLogistica.Repositories;

public class MotivoRepository : IMotivoRepository
{
    private readonly IDbContextFactory<StoreDbContext> _contextFactory;

    public MotivoRepository(
        IDbContextFactory<StoreDbContext> contextFactory)
    {
        _contextFactory = contextFactory;
    }

    // ==========================================
    // LISTAR MOTIVOS
    // ==========================================
    public async Task<IEnumerable<Motivo>> GetAllAsync()
    {
        await using var context =
            await _contextFactory.CreateDbContextAsync();

        return await context.Motivos
            .AsNoTracking()
            .ToListAsync();
    }

    // ==========================================
    // OBTENER MOTIVO POR ID
    // ==========================================
    public async Task<Motivo?> GetByIdAsync(int id)
    {
        await using var context =
            await _contextFactory.CreateDbContextAsync();

        return await context.Motivos
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id);
    }

    // ==========================================
    // AGREGAR MOTIVO
    // ==========================================
    public async Task AddAsync(Motivo motivo)
    {
        await using var context =
            await _contextFactory.CreateDbContextAsync();

        await context.Motivos.AddAsync(motivo);
        await context.SaveChangesAsync();
    }

    // ==========================================
    // ACTUALIZAR MOTIVO
    // ==========================================
    public async Task UpdateAsync(Motivo motivo)
    {
        await using var context =
            await _contextFactory.CreateDbContextAsync();

        context.Motivos.Update(motivo);
        await context.SaveChangesAsync();
    }

    // ==========================================
    // COMPATIBILIDAD CON LA INTERFAZ EXISTENTE
    // ==========================================
    public Task SaveChangesAsync()
    {
        // AddAsync y UpdateAsync ya guardan los cambios.
        return Task.CompletedTask;
    }
}
