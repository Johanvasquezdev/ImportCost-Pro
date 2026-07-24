using Application.Common;
using Application.DTOs.LandedCost;

namespace Application.Contracts;

public interface ILandedCostService
{
    Task<ServiceResult<LandedCostResumenDto>> CalcularAsync(int ordenId);
    Task<ServiceResult> GuardarCalculoOficialAsync(int ordenId);
    Task<ServiceResult<LandedCostResumenDto>> ObtenerCalculoOficialAsync(int ordenId);
}
