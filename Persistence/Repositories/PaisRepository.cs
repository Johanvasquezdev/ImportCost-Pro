using Persistence.Context;
using Persistence.Entities;
using Persistence.Interfaces;

namespace Persistence.Repositories;

// Implementa el repositorio concreto de Pais usando Entity Framework Core.
public class PaisRepository : GenericRepository<Pais>, IPaisRepository
{
    public PaisRepository(AppDbContext context) : base(context)
    {
    }
}

