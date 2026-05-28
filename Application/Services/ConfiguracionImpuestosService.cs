using Application.Common;
using Application.contracts;
using Application.DTOs.ConfiguracionImpuestos;
using Microsoft.EntityFrameworkCore;
using Persistence.Context;
using Persistence.Entities;

namespace Application.Services;

// Define la clase ConfiguracionImpuestosService y agrupa su comportamiento principal.
public class ConfiguracionImpuestosService : IConfiguracionImpuestosService
{
    private readonly AppDbContext _context;

    public ConfiguracionImpuestosService(AppDbContext context)
    {
        _context = context;
    }

    // Ejecuta la operacion ObtenerAsync y devuelve el resultado correspondiente.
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

    // Ejecuta la operacion GuardarAsync y devuelve el resultado correspondiente.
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

            _context.ConfiguracionesImpuestos.Add(config);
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

    // Ejecuta la operacion MapToSelectDto y devuelve el resultado correspondiente.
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
