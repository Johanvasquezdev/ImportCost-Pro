using Application.Contracts;
using Application.DTOs.ConfiguracionImpuestos;
using Persistence.Entities;
using Persistence.Repositories.Interfaces;

namespace Application.Services;

// Coordina las reglas de negocio de la configuracion fiscal global y delega la persistencia al repositorio.
public class ConfiguracionImpuestosService : IConfiguracionImpuestosService
{
    private readonly IConfiguracionImpuestosRepository _repository;

    public ConfiguracionImpuestosService(IConfiguracionImpuestosRepository repository)
    {
        _repository = repository;
    }

    public async Task<ServiceResult<ConfiguracionImpuestosSelectDto>> ObtenerAsync()
    {
        var config = await _repository.GetCurrentAsync();
        return config is null
            ? ServiceResult<ConfiguracionImpuestosSelectDto>.Ok(null!)
            : ServiceResult<ConfiguracionImpuestosSelectDto>.Ok(MapToDto(config));
    }

    public async Task<ServiceResult<ConfiguracionImpuestosSelectDto>> GuardarAsync(ConfiguracionImpuestosCreateDto dto)
    {
        var validation = ServiceValidation.ValidateDto<ConfiguracionImpuestosSelectDto>(dto) ??
            ServiceValidation.ValidatePercentage<ConfiguracionImpuestosSelectDto>(dto?.PorcentajeTasaServicioAduanal ?? 0, "El porcentaje de tasa de servicio aduanal") ??
            ServiceValidation.ValidatePercentage<ConfiguracionImpuestosSelectDto>(dto?.PorcentajeITBISDefecto ?? 0, "El porcentaje de ITBIS por defecto") ??
            ServiceValidation.ValidatePercentage<ConfiguracionImpuestosSelectDto>(dto?.PorcentajeArancelDefecto ?? 0, "El porcentaje de arancel por defecto");
        if (validation is not null)
        {
            return validation;
        }

        var configuraciones = await _repository.GetAllAsync();
        var config = configuraciones.FirstOrDefault(c => c.Activo) ?? configuraciones.FirstOrDefault();

        if (config is null)
        {
            config = new ConfiguracionImpuestos
            {
                PorcentajeTasaServicioAduanal = dto!.PorcentajeTasaServicioAduanal,
                PorcentajeITBISDefecto = dto.PorcentajeITBISDefecto,
                PorcentajeArancelDefecto = dto.PorcentajeArancelDefecto,
                UltimaActualizacion = DateTime.UtcNow,
                Activo = true
            };

            await _repository.AddAsync(config);
        }
        else
        {
            config.PorcentajeTasaServicioAduanal = dto!.PorcentajeTasaServicioAduanal;
            config.PorcentajeITBISDefecto = dto.PorcentajeITBISDefecto;
            config.PorcentajeArancelDefecto = dto.PorcentajeArancelDefecto;
            config.UltimaActualizacion = DateTime.UtcNow;
            config.Activo = true;
            _repository.Update(config);
        }

        var sobrantes = configuraciones.Where(c => c.Id != config.Id).ToList();
        if (sobrantes.Count > 0)
        {
            foreach (var sobrante in sobrantes)
            {
                sobrante.Activo = false;
            }

            _repository.UpdateRange(sobrantes);
        }

        await _repository.SaveChangesAsync();
        return ServiceResult<ConfiguracionImpuestosSelectDto>.Ok(MapToDto(config));
    }

    private static ConfiguracionImpuestosSelectDto MapToDto(ConfiguracionImpuestos config) => new()
    {
        Id = config.Id,
        PorcentajeTasaServicioAduanal = config.PorcentajeTasaServicioAduanal,
        PorcentajeITBISDefecto = config.PorcentajeITBISDefecto,
        PorcentajeArancelDefecto = config.PorcentajeArancelDefecto,
        UltimaActualizacion = config.UltimaActualizacion
    };
}
