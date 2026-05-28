using Persistence.Context;
using Persistence.Entities;
using Persistence.Interfaces;

namespace Persistence.Repositories;

// Implementa el repositorio concreto de CategoriaArancelaria usando Entity Framework Core.
public class CategoriaArancelariaRepository : GenericRepository<CategoriaArancelaria>, ICategoriaArancelariaRepository
{
    public CategoriaArancelariaRepository(AppDbContext context) : base(context)
    {
    }
}

