using Application.Common;
using Persistence.Common;
using Application.DTOs.ConfiguracionImpuestos;
using Microsoft.EntityFrameworkCore;
using Persistence.Entities;
using Persistence.Context;

namespace Persistence.Repositories.ApplicationRepositories;

// Implementa las reglas de aplicacion para gestionar ConfiguracionImpuestos y coordinar su persistencia.
public class ConfiguracionImpuestosApplicationRepository : Application.Contracts.Persistence.IConfiguracionImpuestosRepository
{
    private readonly AppDbContext _context;

    public ConfiguracionImpuestosApplicationRepository(AppDbContext context)
    {
        _context = context;
    }

    // Obtiene la configuracion fiscal vigente usada por los calculos del sistema.
    public async Task<ServiceResult<ConfiguracionImpuestosSelectDto>> ObtenerAsync()
    {
        var configuraciones = await _context.ConfiguracionesImpuestos
            .OrderBy(c => c.Id)
            .ToListAsync();

        if (configuraciones.Count > 1)
        {
            var principal = configuraciones[0];
            _context.ConfiguracionesImpuestos.RemoveRange(configuraciones.Skip(1));
            await _context.SaveChangesAsync();
            return ServiceResult<ConfiguracionImpuestosSelectDto>.Ok(MapToSelectDto(principal));
        }

        var config = configuraciones.FirstOrDefault();
        if (config is null)
        {
            return ServiceResult<ConfiguracionImpuestosSelectDto>.Ok(null!);
        }

        return ServiceResult<ConfiguracionImpuestosSelectDto>.Ok(MapToSelectDto(config));
    }

    // Guarda o actualiza la configuracion fiscal que alimenta los calculos de importacion.
    public async Task<ServiceResult<ConfiguracionImpuestosSelectDto>> GuardarAsync(ConfiguracionImpuestosCreateDto dto)
    {
        var configuraciones = await _context.ConfiguracionesImpuestos
            .OrderBy(c => c.Id)
            .ToListAsync();

        ConfiguracionImpuestos? config = configuraciones.FirstOrDefault();

        if (configuraciones.Count > 1 && config is not null)
        {
            _context.ConfiguracionesImpuestos.RemoveRange(configuraciones.Skip(1));
        }

        if (config is null)
        {
            config = new ConfiguracionImpuestos
            {
                PorcentajeTasaServicioAduanal = dto.PorcentajeTasaServicioAduanal,
                PorcentajeITBISDefecto = dto.PorcentajeITBISDefecto,
                PorcentajeArancelDefecto = dto.PorcentajeArancelDefecto
            };

            await _context.ConfiguracionesImpuestos.AddAsync(config);
        }
        else
        {
            config.PorcentajeTasaServicioAduanal = dto.PorcentajeTasaServicioAduanal;
            config.PorcentajeITBISDefecto = dto.PorcentajeITBISDefecto;
            config.PorcentajeArancelDefecto = dto.PorcentajeArancelDefecto;
        }

        await _context.SaveChangesAsync();

        return ServiceResult<ConfiguracionImpuestosSelectDto>.Ok(MapToSelectDto(config));
    }

    // Convierte la entidad del dominio al DTO que se entrega a la capa web.
    private static ConfiguracionImpuestosSelectDto MapToSelectDto(ConfiguracionImpuestos config)
    {
        return new ConfiguracionImpuestosSelectDto
        {
            Id = config.Id,
            PorcentajeTasaServicioAduanal = config.PorcentajeTasaServicioAduanal,
            PorcentajeITBISDefecto = config.PorcentajeITBISDefecto,
            PorcentajeArancelDefecto = config.PorcentajeArancelDefecto
        };
    }
}
