using Persistence.Context;
using Persistence.Entities;
using Persistence.Interfaces;

namespace Persistence.Repositories;

// Implementa el repositorio concreto de ConfiguracionImpuestos usando Entity Framework Core.
public class ConfiguracionImpuestosRepository : GenericRepository<ConfiguracionImpuestos>, IConfiguracionImpuestosRepository
{
    public ConfiguracionImpuestosRepository(AppDbContext context) : base(context)
    {
    }
}

