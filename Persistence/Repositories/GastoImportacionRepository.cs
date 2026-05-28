using Persistence.Context;
using Persistence.Entities;
using Persistence.Interfaces;

namespace Persistence.Repositories;

// Implementa el repositorio concreto de GastoImportacion usando Entity Framework Core.
public class GastoImportacionRepository : GenericRepository<GastoImportacion>, IGastoImportacionRepository
{
    public GastoImportacionRepository(AppDbContext context) : base(context)
    {
    }
}

