using Application.Common;
using Application.DTOs.LandedCost;

namespace Application.contracts;

// Define las operaciones de aplicacion para gestionar LandedCost desde la capa web.
public interface ILandedCostService
{
    Task<ServiceResult<LandedCostResumenDto>> CalcularAsync(int ordenId);
    Task<ServiceResult> GuardarCalculoOficialAsync(int ordenId);
    Task<ServiceResult<LandedCostResumenDto>> ObtenerCalculoOficialAsync(int ordenId);
}
