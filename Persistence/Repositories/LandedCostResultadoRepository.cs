using Persistence.Context;
using Persistence.Entities;
using Persistence.Interfaces;

namespace Persistence.Repositories;

// Implementa el repositorio concreto de LandedCostResultado usando Entity Framework Core.
public class LandedCostResultadoRepository : GenericRepository<LandedCostResultado>, ILandedCostResultadoRepository
{
    public LandedCostResultadoRepository(AppDbContext context) : base(context)
    {
    }
}

