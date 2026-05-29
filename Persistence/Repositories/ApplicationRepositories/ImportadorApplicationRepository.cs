using Application.Common;
using Persistence.Common;
using Application.DTOs.Importadores;
using Microsoft.EntityFrameworkCore;
using Persistence.Interfaces;
using Persistence.Entities;

namespace Persistence.Repositories.ApplicationRepositories;

// Implementa las reglas de aplicacion para gestionar Importador y coordinar su persistencia.
public class ImportadorApplicationRepository : Application.Contracts.Persistence.IImportadorRepository
{
    private readonly IUnitOfWork _unitOfWork;

    public ImportadorApplicationRepository(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    // Crea un nuevo registro despues de validar duplicados y reglas del negocio.
    public async Task<ServiceResult<ImportadorSelectDto>> CrearAsync(ImportadorCreateDto dto)
    {
        var rnc = dto.RNC.Trim();

        var existe = await _unitOfWork.Importadores.Query(true).AnyAsync(i => i.RNC == rnc);
        if (existe)
        {
            return ServiceResult<ImportadorSelectDto>.Fail("Ya existe un importador registrado con este RNC o identificación fiscal.");
        }

        var importador = new Importador
        {
            Nombre = dto.Nombre,
            RNC = rnc,
            Telefono = dto.Telefono,
            Email = dto.Email,
            Direccion = dto.Direccion,
            Activo = dto.Activo
        };

        await _unitOfWork.Importadores.AddAsync(importador);
        await _unitOfWork.SaveChangesAsync();

        return ServiceResult<ImportadorSelectDto>.Ok(MapToSelectDto(importador));
    }

    // Actualiza un registro existente cuidando las reglas que protegen datos historicos.
    public async Task<ServiceResult<ImportadorSelectDto>> ActualizarAsync(ImportadorEditDto dto)
    {
        var importador = await _unitOfWork.Importadores.Query(true).FirstOrDefaultAsync(i => i.Id == dto.Id);
        if (importador is null)
        {
            return ServiceResult<ImportadorSelectDto>.Fail("Importador no encontrado.");
        }

        var rnc = dto.RNC.Trim();
        var existe = await _unitOfWork.Importadores.Query(true).AnyAsync(i => i.Id != dto.Id && i.RNC == rnc);
        if (existe)
        {
            return ServiceResult<ImportadorSelectDto>.Fail("Ya existe un importador registrado con este RNC o identificación fiscal.");
        }

        importador.Nombre = dto.Nombre;
        importador.RNC = rnc;
        importador.Telefono = dto.Telefono;
        importador.Email = dto.Email;
        importador.Direccion = dto.Direccion;
        importador.Activo = dto.Activo;

        await _unitOfWork.SaveChangesAsync();

        return ServiceResult<ImportadorSelectDto>.Ok(MapToSelectDto(importador));
    }

    // Desactiva el registro mediante soft delete cuando no tiene dependencias bloqueantes.
    public async Task<ServiceResult> EliminarAsync(int id)
    {
        var importador = await _unitOfWork.Importadores.Query(true).FirstOrDefaultAsync(i => i.Id == id);
        if (importador is null)
        {
            return ServiceResult.Fail("Importador no encontrado.");
        }

        var tieneOrdenes = await _unitOfWork.OrdenesImportacion.Query(true).AnyAsync(o => o.ImportadorId == id);
        if (tieneOrdenes)
        {
            return ServiceResult.Fail("No se puede eliminar este importador porque tiene órdenes de importación asociadas.");
        }

        _unitOfWork.Importadores.Remove(importador);
        await _unitOfWork.SaveChangesAsync();

        return ServiceResult.Ok();
    }

    // Busca un registro por su identificador y lo devuelve como DTO para la capa web.
    public async Task<ServiceResult<ImportadorSelectDto>> ObtenerPorIdAsync(int id)
    {
        var importador = await _unitOfWork.Importadores.Query(true).FirstOrDefaultAsync(i => i.Id == id);
        if (importador is null)
        {
            return ServiceResult<ImportadorSelectDto>.Fail("Importador no encontrado.");
        }

        return ServiceResult<ImportadorSelectDto>.Ok(MapToSelectDto(importador));
    }

    // Devuelve solo los registros activos que pueden usarse en nuevas operaciones.
    public async Task<ServiceResult<IEnumerable<ImportadorSelectDto>>> ObtenerActivosAsync()
    {
        var importadores = await _unitOfWork.Importadores.Query(true)
            .Where(i => i.Activo)
            .OrderBy(i => i.Nombre)
            .Select(i => new ImportadorSelectDto
            {
                Id = i.Id,
                Nombre = i.Nombre,
                RNC = i.RNC
            })
            .ToListAsync();

        return ServiceResult<IEnumerable<ImportadorSelectDto>>.Ok(importadores);
    }

    // Devuelve todos los registros para consultas administrativas, incluyendo estados no activos cuando aplica.
    public async Task<ServiceResult<IEnumerable<ImportadorSelectDto>>> ObtenerTodosAsync()
    {
        var importadores = await _unitOfWork.Importadores.Query(true)
            .OrderBy(i => i.Nombre)
            .Select(i => new ImportadorSelectDto
            {
                Id = i.Id,
                Nombre = i.Nombre,
                RNC = i.RNC
            })
            .ToListAsync();

        return ServiceResult<IEnumerable<ImportadorSelectDto>>.Ok(importadores);
    }

    // Convierte la entidad del dominio al DTO que se entrega a la capa web.
    private static ImportadorSelectDto MapToSelectDto(Importador importador)
    {
        return new ImportadorSelectDto
        {
            Id = importador.Id,
            Nombre = importador.Nombre,
            RNC = importador.RNC
        };
    }
}
