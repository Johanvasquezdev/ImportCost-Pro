using Application.Common;
using Application.DTOs.LandedCost;

namespace Application.Interfaces;

// Define las operaciones de persistencia requeridas para leer y guardar datos de landed cost.
public interface ILandedCostRepository
{
    Task<LandedCostCalculoDataDto?> ObtenerDatosParaCalculoAsync(int ordenId);
    Task<bool> ExisteCalculoOficialAsync(int ordenId);
    Task<ServiceResult> GuardarCalculoOficialAsync(LandedCostResumenDto calculo);
    Task<ServiceResult<LandedCostResumenDto>> ObtenerCalculoOficialAsync(int ordenId);
}
