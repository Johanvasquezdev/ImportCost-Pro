using Microsoft.EntityFrameworkCore;
using Persistence.Context;
using Persistence.Entities;
using Persistence.Repositories.Interfaces;

namespace Persistence.Repositories;

// Implementa consultas y persistencia basica de la configuracion fiscal global.
public class ConfiguracionImpuestosRepository : IConfiguracionImpuestosRepository
{
    private readonly AppDbContext _context;

    public ConfiguracionImpuestosRepository(AppDbContext context)
    {
        _context = context;
    }

    public Task<ConfiguracionImpuestos?> GetCurrentAsync() =>
        _context.ConfiguracionesImpuestos.AsNoTracking().Where(c => c.Activo).OrderBy(c => c.Id).FirstOrDefaultAsync();

    public async Task<IReadOnlyList<ConfiguracionImpuestos>> GetAllAsync() =>
        await _context.ConfiguracionesImpuestos.OrderBy(c => c.Id).ToListAsync();

    public Task AddAsync(ConfiguracionImpuestos entity) => _context.ConfiguracionesImpuestos.AddAsync(entity).AsTask();

    public void Update(ConfiguracionImpuestos entity) => _context.ConfiguracionesImpuestos.Update(entity);

    public void UpdateRange(IEnumerable<ConfiguracionImpuestos> entities) => _context.ConfiguracionesImpuestos.UpdateRange(entities);

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default) =>
        _context.SaveChangesAsync(cancellationToken);
}
