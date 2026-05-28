using Persistence.Context;
using Persistence.Entities;
using Persistence.Interfaces;

namespace Persistence.Repositories;

// Implementa el repositorio concreto de Moneda usando Entity Framework Core.
public class MonedaRepository : GenericRepository<Moneda>, IMonedaRepository
{
    public MonedaRepository(AppDbContext context) : base(context)
    {
    }
}

