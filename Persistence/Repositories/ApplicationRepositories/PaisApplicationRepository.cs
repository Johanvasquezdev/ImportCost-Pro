using Application.Common;
using Persistence.Common;
using Application.DTOs.Paises;
using Microsoft.EntityFrameworkCore;
using Persistence.Interfaces;
using Persistence.Entities;

namespace Persistence.Repositories.ApplicationRepositories;

// Implementa las reglas de aplicacion para gestionar Pais y coordinar su persistencia.
public class PaisApplicationRepository : Application.Contracts.Persistence.IPaisRepository
{
    private readonly IUnitOfWork _unitOfWork;

    public PaisApplicationRepository(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    // Crea un nuevo registro despues de validar duplicados y reglas del negocio.
    public async Task<ServiceResult<PaisSelectDto>> CrearAsync(PaisCreateDto dto)
    {
        var codigoISO = dto.CodigoISO.Trim().ToUpper();

        var existe = await _unitOfWork.Paises.Query(true).AnyAsync(p => p.CodigoISO == codigoISO);
        if (existe)
        {
            return ServiceResult<PaisSelectDto>.Fail("Ya existe un país registrado con este código ISO.");
        }

        var pais = new Pais
        {
            Nombre = dto.Nombre,
            CodigoISO = codigoISO,
            Activo = dto.Activo
        };

        await _unitOfWork.Paises.AddAsync(pais);
        await _unitOfWork.SaveChangesAsync();

        return ServiceResult<PaisSelectDto>.Ok(MapToSelectDto(pais));
    }

    // Actualiza un registro existente cuidando las reglas que protegen datos historicos.
    public async Task<ServiceResult<PaisSelectDto>> ActualizarAsync(PaisEditDto dto)
    {
        var pais = await _unitOfWork.Paises.Query(true).FirstOrDefaultAsync(p => p.Id == dto.Id);
        if (pais is null)
        {
            return ServiceResult<PaisSelectDto>.Fail("País no encontrado.");
        }

        var codigoISO = dto.CodigoISO.Trim().ToUpper();
        var existe = await _unitOfWork.Paises.Query(true).AnyAsync(p => p.Id != dto.Id && p.CodigoISO == codigoISO);
        if (existe)
        {
            return ServiceResult<PaisSelectDto>.Fail("Ya existe un país registrado con este código ISO.");
        }

        pais.Nombre = dto.Nombre;
        pais.CodigoISO = codigoISO;
        pais.Activo = dto.Activo;

        await _unitOfWork.SaveChangesAsync();

        return ServiceResult<PaisSelectDto>.Ok(MapToSelectDto(pais));
    }

    // Desactiva el registro mediante soft delete cuando no tiene dependencias bloqueantes.
    public async Task<ServiceResult> EliminarAsync(int id)
    {
        var pais = await _unitOfWork.Paises.Query(true).FirstOrDefaultAsync(p => p.Id == id);
        if (pais is null)
        {
            return ServiceResult.Fail("País no encontrado.");
        }

        var tieneProveedores = await _unitOfWork.Proveedores.Query(true).AnyAsync(p => p.PaisId == id);
        bool tieneImportadores;
        try
        {
            tieneImportadores = await _unitOfWork.Importadores.Query(true).AnyAsync(i => EF.Property<int>(i, "PaisId") == id);
        }
        catch (InvalidOperationException)
        {
            return ServiceResult.Fail("No se puede validar la relación de país con importadores porque la propiedad PaisId no está configurada en el modelo.");
        }
        var tieneProductos = await _unitOfWork.Productos.Query(true).AnyAsync(p => p.PaisId == id);
        var tieneOrdenes = await _unitOfWork.OrdenesImportacion.Query(true).AnyAsync(o => o.PaisOrigenId == id);

        if (tieneProveedores || tieneImportadores || tieneProductos || tieneOrdenes)
        {
            return ServiceResult.Fail("No se puede eliminar este país porque está asociado a otros registros del sistema.");
        }

        _unitOfWork.Paises.Remove(pais);
        await _unitOfWork.SaveChangesAsync();

        return ServiceResult.Ok();
    }

    // Busca un registro por su identificador y lo devuelve como DTO para la capa web.
    public async Task<ServiceResult<PaisSelectDto>> ObtenerPorIdAsync(int id)
    {
        var pais = await _unitOfWork.Paises.Query(true).FirstOrDefaultAsync(p => p.Id == id);
        if (pais is null)
        {
            return ServiceResult<PaisSelectDto>.Fail("País no encontrado.");
        }

        return ServiceResult<PaisSelectDto>.Ok(MapToSelectDto(pais));
    }

    // Devuelve solo los registros activos que pueden usarse en nuevas operaciones.
    public async Task<ServiceResult<IEnumerable<PaisSelectDto>>> ObtenerActivosAsync()
    {
        var paises = await _unitOfWork.Paises.Query(true)
            .Where(p => p.Activo)
            .OrderBy(p => p.Nombre)
            .Select(p => new PaisSelectDto
            {
                Id = p.Id,
                Nombre = p.Nombre,
                CodigoISO = p.CodigoISO,
                Activo = p.Activo
            })
            .ToListAsync();

        return ServiceResult<IEnumerable<PaisSelectDto>>.Ok(paises);
    }

    // Devuelve todos los registros para consultas administrativas, incluyendo estados no activos cuando aplica.
    public async Task<ServiceResult<IEnumerable<PaisSelectDto>>> ObtenerTodosAsync()
    {
        var paises = await _unitOfWork.Paises.Query(true)
            .OrderBy(p => p.Nombre)
            .Select(p => new PaisSelectDto
            {
                Id = p.Id,
                Nombre = p.Nombre,
                CodigoISO = p.CodigoISO,
                Activo = p.Activo
            })
            .ToListAsync();

        return ServiceResult<IEnumerable<PaisSelectDto>>.Ok(paises);
    }

    // Convierte la entidad del dominio al DTO que se entrega a la capa web.
    private static PaisSelectDto MapToSelectDto(Pais pais)
    {
        return new PaisSelectDto
        {
            Id = pais.Id,
            Nombre = pais.Nombre,
            CodigoISO = pais.CodigoISO,
            Activo = pais.Activo
        };
    }
}
