using Application.Common;
using Application.DTOs.LandedCost;

namespace Application.contracts;

// Define el contrato ILandedCostService para exponer operaciones de esta capa.
public interface ILandedCostService
{
    Task<ServiceResult<LandedCostResumenDto>> CalcularAsync(int ordenId);
    Task<ServiceResult> GuardarCalculoOficialAsync(int ordenId);
    Task<ServiceResult<LandedCostResumenDto>> ObtenerCalculoOficialAsync(int ordenId);
}
