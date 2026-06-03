using Microsoft.EntityFrameworkCore;
using Persistence.Context;
using Persistence.Entities;
using Persistence.Repositories.Interfaces;

namespace Persistence.Repositories;

// Implementa consultas y persistencia basica de ordenes de importacion.
public class OrdenImportacionRepository : IOrdenImportacionRepository
{
    private readonly AppDbContext _context;

    public OrdenImportacionRepository(AppDbContext context)
    {
        _context = context;
    }

    public Task<OrdenImportacion?> GetByIdAsync(int id) =>
        _context.OrdenesImportacion
            .Include(o => o.Importador)
            .Include(o => o.Proveedor)
            .Include(o => o.PaisOrigen)
            .Include(o => o.Moneda)
            .FirstOrDefaultAsync(o => o.Id == id);

    public async Task<IReadOnlyList<OrdenImportacion>> GetAllAsync() =>
        await _context.OrdenesImportacion
            .AsNoTracking()
            .Include(o => o.Importador)
            .Include(o => o.Proveedor)
            .Include(o => o.PaisOrigen)
            .Include(o => o.Moneda)
            .OrderByDescending(o => o.FechaOrden)
            .ThenBy(o => o.NumeroOrden)
            .ToListAsync();

    public Task<bool> ExistsNumeroOrdenAsync(string numeroOrden, int? excludeId = null) =>
        _context.OrdenesImportacion.AnyAsync(o => o.NumeroOrden == numeroOrden && (!excludeId.HasValue || o.Id != excludeId.Value));

    public Task<bool> HasOfficialCalculationAsync(int id) =>
        _context.LandedCostResultados.AnyAsync(r => r.OrdenImportacionId == id);

    public Task<bool> HasProductsAsync(int id) =>
        _context.DetallesProducto.AnyAsync(d => d.OrdenImportacionId == id);

    public Task<decimal?> GetOfficialImportCostTotalAsync(int id) =>
        _context.LandedCostResultados
            .Where(r => r.OrdenImportacionId == id)
            .Select(r => (decimal?)r.CostoTotalImportacion)
            .FirstOrDefaultAsync();

    public Task AddAsync(OrdenImportacion entity) => _context.OrdenesImportacion.AddAsync(entity).AsTask();

    public void Update(OrdenImportacion entity) => _context.OrdenesImportacion.Update(entity);

    public void Remove(OrdenImportacion entity) => _context.OrdenesImportacion.Remove(entity);

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default) =>
        _context.SaveChangesAsync(cancellationToken);
}
