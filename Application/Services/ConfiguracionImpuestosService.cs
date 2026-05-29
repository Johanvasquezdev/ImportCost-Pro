using Application.DTOs.ConfiguracionImpuestos;
using Application.Contracts.Persistence;
using Application.contracts;

namespace Application.Services;

// Coordina la entrada de la capa de aplicacion para ConfiguracionImpuestos y delega la persistencia a contratos internos.
public class ConfiguracionImpuestosService : IConfiguracionImpuestosService
{
    private readonly IConfiguracionImpuestosRepository _repository;

    public ConfiguracionImpuestosService(IConfiguracionImpuestosRepository repository)
    {
        _repository = repository;
    }

    public Task<ServiceResult<ConfiguracionImpuestosSelectDto>> ObtenerAsync() => _repository.ObtenerAsync();
    public Task<ServiceResult<ConfiguracionImpuestosSelectDto>> GuardarAsync(ConfiguracionImpuestosCreateDto dto) => _repository.GuardarAsync(dto);
}
