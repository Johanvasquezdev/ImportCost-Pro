using Application.DTOs.ConfiguracionImpuestos;
using Application.Interfaces;
using Application.Contracts;

namespace Application.Services;

// Coordina las validaciones de aplicacion para ConfiguracionImpuestos antes de delegar la persistencia.
public class ConfiguracionImpuestosService : IConfiguracionImpuestosService
{
    private readonly IConfiguracionImpuestosRepository _repository;

    public ConfiguracionImpuestosService(IConfiguracionImpuestosRepository repository)
    {
        _repository = repository;
    }

    public Task<ServiceResult<ConfiguracionImpuestosSelectDto>> ObtenerAsync() => _repository.ObtenerAsync();

    // Valida porcentajes visibles entre 0 y 100 antes de guardar la configuracion fiscal.
    public Task<ServiceResult<ConfiguracionImpuestosSelectDto>> GuardarAsync(ConfiguracionImpuestosCreateDto dto)
    {
        var validation = ServiceValidation.ValidateDto<ConfiguracionImpuestosSelectDto>(dto);
        if (validation is not null)
        {
            return Task.FromResult(validation);
        }

        validation = ServiceValidation.ValidatePercentage<ConfiguracionImpuestosSelectDto>(dto.PorcentajeTasaServicioAduanal, "El porcentaje de tasa de servicio aduanal") ??
            ServiceValidation.ValidatePercentage<ConfiguracionImpuestosSelectDto>(dto.PorcentajeITBISDefecto, "El porcentaje de ITBIS por defecto") ??
            ServiceValidation.ValidatePercentage<ConfiguracionImpuestosSelectDto>(dto.PorcentajeArancelDefecto, "El porcentaje de arancel por defecto");

        return validation is not null ? Task.FromResult(validation) : _repository.GuardarAsync(dto);
    }
}
