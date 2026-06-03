using Microsoft.EntityFrameworkCore;
using Persistence.Context;
using Persistence.Entities;
using Persistence.Repositories.Interfaces;

namespace Persistence.Repositories;

// Implementa consultas y persistencia basica para calculos oficiales de landed cost.
public class LandedCostRepository : ILandedCostRepository
{
    private readonly AppDbContext _context;

    public LandedCostRepository(AppDbContext context)
    {
        _context = context;
    }

    public Task<OrdenImportacion?> GetOrderForCalculationAsync(int ordenId) =>
        _context.OrdenesImportacion
            .Include(o => o.Moneda)
            .Include(o => o.DetallesProducto)
                .ThenInclude(d => d.Producto)
                    .ThenInclude(p => p!.CategoriaArancelaria)
            .Include(o => o.GastosImportacion)
                .ThenInclude(g => g.Moneda)
            .FirstOrDefaultAsync(o => o.Id == ordenId);

    public Task<Moneda?> GetActiveLocalCurrencyAsync() =>
        _context.Monedas.AsNoTracking().FirstOrDefaultAsync(m => m.EsMonedaLocal && m.Activo);

    public Task<ConfiguracionImpuestos?> GetActiveTaxConfigurationAsync() =>
        _context.ConfiguracionesImpuestos.AsNoTracking().Where(c => c.Activo).OrderBy(c => c.Id).FirstOrDefaultAsync();

    public Task<bool> ExistsOfficialCalculationAsync(int ordenId) =>
        _context.LandedCostResultados.AnyAsync(r => r.OrdenImportacionId == ordenId);

    public Task<LandedCostResultado?> GetOfficialCalculationAsync(int ordenId) =>
        _context.LandedCostResultados
            .AsNoTracking()
            .Include(r => r.MonedaLocal)
            .Include(r => r.OrdenImportacion)
            .Include(r => r.Gastos)
                .ThenInclude(g => g.Moneda)
            .Include(r => r.Detalles)
                .ThenInclude(d => d.Producto)
            .FirstOrDefaultAsync(r => r.OrdenImportacionId == ordenId);

    public Task AddOfficialCalculationAsync(LandedCostResultado resultado) =>
        _context.LandedCostResultados.AddAsync(resultado).AsTask();

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default) =>
        _context.SaveChangesAsync(cancellationToken);
}
