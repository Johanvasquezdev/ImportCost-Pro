using Application.Common;
using Application.DTOs.LandedCost;

namespace Application.Contracts.Persistence;

// Define las operaciones de persistencia requeridas para gestionar LandedCost desde la capa web.
public interface ILandedCostRepository
{
    Task<ServiceResult<LandedCostResumenDto>> CalcularAsync(int ordenId);
    Task<ServiceResult> GuardarCalculoOficialAsync(int ordenId);
    Task<ServiceResult<LandedCostResumenDto>> ObtenerCalculoOficialAsync(int ordenId);
}
