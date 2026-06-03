using Microsoft.EntityFrameworkCore;
using Persistence.Context;
using Persistence.Entities;
using Persistence.Repositories.Interfaces;

namespace Persistence.Repositories;

// Implementa consultas y persistencia basica de tasas de cambio.
public class TasaCambioRepository : ITasaCambioRepository
{
    private readonly AppDbContext _context;

    public TasaCambioRepository(AppDbContext context)
    {
        _context = context;
    }

    public Task<TasaCambio?> GetByIdAsync(int id) =>
        _context.TasasCambio.Include(t => t.MonedaOrigen).Include(t => t.MonedaDestino).FirstOrDefaultAsync(t => t.Id == id);

    public async Task<IReadOnlyList<TasaCambio>> GetAllAsync() =>
        await _context.TasasCambio.AsNoTracking().Include(t => t.MonedaOrigen).Include(t => t.MonedaDestino).OrderByDescending(t => t.FechaVigencia).ToListAsync();

    public async Task<IReadOnlyList<TasaCambio>> GetActiveAsync() =>
        await _context.TasasCambio.AsNoTracking().Include(t => t.MonedaOrigen).Include(t => t.MonedaDestino).Where(t => t.Activo).OrderByDescending(t => t.FechaVigencia).ToListAsync();

    public Task<TasaCambio?> GetCurrentRateAsync(int monedaOrigenId, int monedaDestinoId, DateTime fecha) =>
        _context.TasasCambio
            .AsNoTracking()
            .Include(t => t.MonedaOrigen)
            .Include(t => t.MonedaDestino)
            .Where(t => t.MonedaOrigenId == monedaOrigenId && t.MonedaDestinoId == monedaDestinoId && t.Activo && t.FechaVigencia <= fecha)
            .OrderByDescending(t => t.FechaVigencia)
            .FirstOrDefaultAsync();

    public Task AddAsync(TasaCambio entity) => _context.TasasCambio.AddAsync(entity).AsTask();

    public void Update(TasaCambio entity) => _context.TasasCambio.Update(entity);

    public void Remove(TasaCambio entity) => _context.TasasCambio.Remove(entity);

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default) =>
        _context.SaveChangesAsync(cancellationToken);
}
