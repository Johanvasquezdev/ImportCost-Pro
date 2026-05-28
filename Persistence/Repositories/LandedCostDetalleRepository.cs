using Persistence.Context;
using Persistence.Entities;
using Persistence.Interfaces;

namespace Persistence.Repositories;

// Implementa el repositorio concreto de LandedCostDetalle usando Entity Framework Core.
public class LandedCostDetalleRepository : GenericRepository<LandedCostDetalle>, ILandedCostDetalleRepository
{
    public LandedCostDetalleRepository(AppDbContext context) : base(context)
    {
    }
}

