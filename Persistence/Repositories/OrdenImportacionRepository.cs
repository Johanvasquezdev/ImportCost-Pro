using Persistence.Context;
using Persistence.Entities;
using Persistence.Interfaces;

namespace Persistence.Repositories;

// Implementa el repositorio concreto de OrdenImportacion usando Entity Framework Core.
public class OrdenImportacionRepository : GenericRepository<OrdenImportacion>, IOrdenImportacionRepository
{
    public OrdenImportacionRepository(AppDbContext context) : base(context)
    {
    }
}

