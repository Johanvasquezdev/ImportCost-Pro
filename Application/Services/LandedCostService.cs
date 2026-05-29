using Application.DTOs.LandedCost;
using Application.Contracts.Persistence;
using Application.contracts;

namespace Application.Services;

// Coordina la entrada de la capa de aplicacion para LandedCost y delega la persistencia a contratos internos.
public class LandedCostService : ILandedCostService
{
    private readonly ILandedCostRepository _repository;

    public LandedCostService(ILandedCostRepository repository)
    {
        _repository = repository;
    }

    public Task<ServiceResult<LandedCostResumenDto>> CalcularAsync(int ordenId) => _repository.CalcularAsync(ordenId);
    public Task<ServiceResult> GuardarCalculoOficialAsync(int ordenId) => _repository.GuardarCalculoOficialAsync(ordenId);
    public Task<ServiceResult<LandedCostResumenDto>> ObtenerCalculoOficialAsync(int ordenId) => _repository.ObtenerCalculoOficialAsync(ordenId);
}
