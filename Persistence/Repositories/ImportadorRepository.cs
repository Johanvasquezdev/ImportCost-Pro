using Persistence.Context;
using Persistence.Entities;
using Persistence.Interfaces;

namespace Persistence.Repositories;

// Implementa el repositorio concreto de Importador usando Entity Framework Core.
public class ImportadorRepository : GenericRepository<Importador>, IImportadorRepository
{
    public ImportadorRepository(AppDbContext context) : base(context)
    {
    }
}

