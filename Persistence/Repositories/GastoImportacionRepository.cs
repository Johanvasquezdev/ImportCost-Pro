using Microsoft.EntityFrameworkCore;
using Persistence.Common;
using Persistence.Context;
using Persistence.Entities;
using Persistence.Repositories.Interfaces;

namespace Persistence.Repositories;

// Implementa consultas y persistencia basica de gastos de importacion.
public class GastoImportacionRepository : IGastoImportacionRepository
{
    private readonly AppDbContext _context;

    public GastoImportacionRepository(AppDbContext context)
    {
        _context = context;
    }

    public Task<GastoImportacion?> GetByIdAsync(int id) =>
        _context.GastosImportacion.Include(g => g.OrdenImportacion).Include(g => g.Moneda).FirstOrDefaultAsync(g => g.Id == id);

    public async Task<IReadOnlyList<GastoImportacion>> GetByOrderAsync(int ordenId) =>
        await _context.GastosImportacion.AsNoTracking().Include(g => g.Moneda).Where(g => g.OrdenImportacionId == ordenId).OrderBy(g => g.Id).ToListAsync();

    public Task<EstadoOrden?> GetOrderStateByExpenseAsync(int id) =>
        _context.GastosImportacion.Where(g => g.Id == id).Select(g => (EstadoOrden?)g.OrdenImportacion!.Estado).FirstOrDefaultAsync();

    public Task<bool> ExistsTypeInOrderAsync(int ordenId, TipoGasto tipo) =>
        _context.GastosImportacion.AnyAsync(g => g.OrdenImportacionId == ordenId && g.Tipo == tipo);

    public Task AddAsync(GastoImportacion entity) => _context.GastosImportacion.AddAsync(entity).AsTask();

    public void Update(GastoImportacion entity) => _context.GastosImportacion.Update(entity);

    public void Remove(GastoImportacion entity) => _context.GastosImportacion.Remove(entity);

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default) =>
        _context.SaveChangesAsync(cancellationToken);

    public async Task<IReadOnlyList<GastoImportacion>> GetAllAsync() =>
    await _context.GastosImportacion.Include(g => g.OrdenImportacion).Include(g => g.Moneda)
        .AsNoTracking().OrderByDescending(g => g.Fecha).ToListAsync();
}
