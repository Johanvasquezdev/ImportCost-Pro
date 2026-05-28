using Persistence.Context;
using Persistence.Entities;
using Persistence.Interfaces;

namespace Persistence.Repositories;

// Implementa el repositorio concreto de TasaCambio usando Entity Framework Core.
public class TasaCambioRepository : GenericRepository<TasaCambio>, ITasaCambioRepository
{
    public TasaCambioRepository(AppDbContext context) : base(context)
    {
    }
}

