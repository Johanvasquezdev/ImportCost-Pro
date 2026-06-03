using Microsoft.EntityFrameworkCore;
using Persistence.Context;
using Persistence.Entities;
using Persistence.Repositories.Interfaces;

namespace Persistence.Repositories;

// Implementa consultas y persistencia basica del catalogo de monedas.
public class MonedaRepository : IMonedaRepository
{
    private readonly AppDbContext _context;

    public MonedaRepository(AppDbContext context)
    {
        _context = context;
    }

    public Task<Moneda?> GetByIdAsync(int id) => _context.Monedas.FirstOrDefaultAsync(m => m.Id == id);

    public async Task<IReadOnlyList<Moneda>> GetAllAsync() =>
        await _context.Monedas.AsNoTracking().OrderBy(m => m.Nombre).ToListAsync();

    public async Task<IReadOnlyList<Moneda>> GetActiveAsync() =>
        await _context.Monedas.AsNoTracking().Where(m => m.Activo).OrderBy(m => m.Nombre).ToListAsync();

    public Task<Moneda?> GetLocalCurrencyAsync() =>
        _context.Monedas.AsNoTracking().FirstOrDefaultAsync(m => m.EsMonedaLocal && m.Activo);

    public Task<bool> ExistsCodigoIsoAsync(string codigoIso, int? excludeId = null) =>
        _context.Monedas.AnyAsync(m => m.CodigoISO == codigoIso && (!excludeId.HasValue || m.Id != excludeId.Value));

    public Task<bool> ExistsLocalCurrencyAsync(int? excludeId = null) =>
        _context.Monedas.AnyAsync(m => m.EsMonedaLocal && m.Activo && (!excludeId.HasValue || m.Id != excludeId.Value));

    public async Task<bool> IsInUseAsync(int id) =>
        await _context.Proveedores.AnyAsync(p => p.MonedaId == id) ||
        await _context.OrdenesImportacion.AnyAsync(o => o.MonedaId == id) ||
        await _context.GastosImportacion.AnyAsync(g => g.MonedaId == id) ||
        await _context.TasasCambio.AnyAsync(t => t.MonedaOrigenId == id || t.MonedaDestinoId == id);

    public Task AddAsync(Moneda entity) => _context.Monedas.AddAsync(entity).AsTask();

    public void Update(Moneda entity) => _context.Monedas.Update(entity);

    public void Remove(Moneda entity) => _context.Monedas.Remove(entity);

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default) =>
        _context.SaveChangesAsync(cancellationToken);
}
