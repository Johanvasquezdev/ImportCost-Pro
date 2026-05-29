using Application.Common;
using Persistence.Common;
using Application.DTOs.CategoriasArancelarias;
using Microsoft.EntityFrameworkCore;
using Persistence.Interfaces;
using Persistence.Entities;

namespace Persistence.Repositories.ApplicationRepositories;

// Implementa las reglas de aplicacion para gestionar CategoriaArancelaria y coordinar su persistencia.
public class CategoriaArancelariaApplicationRepository : Application.Contracts.Persistence.ICategoriaArancelariaRepository
{
    private readonly IUnitOfWork _unitOfWork;

    public CategoriaArancelariaApplicationRepository(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    // Crea un nuevo registro despues de validar duplicados y reglas del negocio.
    public async Task<ServiceResult<CategoriaArancelariaSelectDto>> CrearAsync(CategoriaArancelariaCreateDto dto)
    {
        var categoria = new CategoriaArancelaria
        {
            Nombre = dto.Nombre,
            Codigo = dto.Codigo,
            PorcentajeArancel = dto.PorcentajeArancel,
            AplicaITBIS = dto.AplicaITBIS,
            PorcentajeITBIS = dto.PorcentajeITBIS,
            AplicaImpuestoSelectivo = dto.AplicaImpuestoSelectivo,
            PorcentajeImpuestoSelectivo = dto.PorcentajeImpuestoSelectivo,
            Activa = dto.Activa
        };

        await _unitOfWork.CategoriasArancelarias.AddAsync(categoria);
        await _unitOfWork.SaveChangesAsync();

        return ServiceResult<CategoriaArancelariaSelectDto>.Ok(MapToSelectDto(categoria));
    }

    // Actualiza un registro existente cuidando las reglas que protegen datos historicos.
    public async Task<ServiceResult<CategoriaArancelariaSelectDto>> ActualizarAsync(CategoriaArancelariaEditDto dto)
    {
        var categoria = await _unitOfWork.CategoriasArancelarias.Query(true).FirstOrDefaultAsync(c => c.Id == dto.Id);
        if (categoria is null)
        {
            return ServiceResult<CategoriaArancelariaSelectDto>.Fail("Categoría arancelaria no encontrada.");
        }

        var estaEnUso = await _unitOfWork.Productos.Query(true).AnyAsync(p => p.CategoriaArancelariaId == dto.Id);

        var cambioFiscal =
            categoria.PorcentajeArancel != dto.PorcentajeArancel ||
            categoria.AplicaITBIS != dto.AplicaITBIS ||
            categoria.PorcentajeITBIS != dto.PorcentajeITBIS ||
            categoria.AplicaImpuestoSelectivo != dto.AplicaImpuestoSelectivo ||
            categoria.PorcentajeImpuestoSelectivo != dto.PorcentajeImpuestoSelectivo;

        if (estaEnUso && cambioFiscal)
        {
            return ServiceResult<CategoriaArancelariaSelectDto>.Fail("No se pueden modificar los campos fiscales de una categoría que está siendo utilizada por productos.");
        }

        categoria.Nombre = dto.Nombre;
        categoria.Codigo = dto.Codigo;
        categoria.Activa = dto.Activa;

        if (!estaEnUso)
        {
            categoria.PorcentajeArancel = dto.PorcentajeArancel;
            categoria.AplicaITBIS = dto.AplicaITBIS;
            categoria.PorcentajeITBIS = dto.PorcentajeITBIS;
            categoria.AplicaImpuestoSelectivo = dto.AplicaImpuestoSelectivo;
            categoria.PorcentajeImpuestoSelectivo = dto.PorcentajeImpuestoSelectivo;
        }

        await _unitOfWork.SaveChangesAsync();

        return ServiceResult<CategoriaArancelariaSelectDto>.Ok(MapToSelectDto(categoria));
    }

    // Desactiva el registro mediante soft delete cuando no tiene dependencias bloqueantes.
    public async Task<ServiceResult> EliminarAsync(int id)
    {
        var categoria = await _unitOfWork.CategoriasArancelarias.Query(true).FirstOrDefaultAsync(c => c.Id == id);
        if (categoria is null)
        {
            return ServiceResult.Fail("Categoría arancelaria no encontrada.");
        }

        var tieneProductos = await _unitOfWork.Productos.Query(true).AnyAsync(p => p.CategoriaArancelariaId == id);
        if (tieneProductos)
        {
            return ServiceResult.Fail("No se puede eliminar esta categoría porque está asociada a productos.");
        }

        _unitOfWork.CategoriasArancelarias.Remove(categoria);
        await _unitOfWork.SaveChangesAsync();

        return ServiceResult.Ok();
    }

    // Busca un registro por su identificador y lo devuelve como DTO para la capa web.
    public async Task<ServiceResult<CategoriaArancelariaSelectDto>> ObtenerPorIdAsync(int id)
    {
        var categoria = await _unitOfWork.CategoriasArancelarias.Query(true).FirstOrDefaultAsync(c => c.Id == id);
        if (categoria is null)
        {
            return ServiceResult<CategoriaArancelariaSelectDto>.Fail("Categoría arancelaria no encontrada.");
        }

        return ServiceResult<CategoriaArancelariaSelectDto>.Ok(MapToSelectDto(categoria));
    }

    // Devuelve las categorias arancelarias activas que pueden asignarse a productos importados.
    public async Task<ServiceResult<IEnumerable<CategoriaArancelariaSelectDto>>> ObtenerActivasAsync()
    {
        var categorias = await _unitOfWork.CategoriasArancelarias.Query(true)
            .Where(c => c.Activa)
            .OrderBy(c => c.Nombre)
            .Select(c => new CategoriaArancelariaSelectDto
            {
                Id = c.Id,
                Nombre = c.Nombre,
                Codigo = c.Codigo,
                PorcentajeArancel = c.PorcentajeArancel,
                AplicaITBIS = c.AplicaITBIS,
                PorcentajeITBIS = c.PorcentajeITBIS,
                AplicaImpuestoSelectivo = c.AplicaImpuestoSelectivo,
                PorcentajeImpuestoSelectivo = c.PorcentajeImpuestoSelectivo
            })
            .ToListAsync();

        return ServiceResult<IEnumerable<CategoriaArancelariaSelectDto>>.Ok(categorias);
    }

    // Devuelve todos los registros para consultas administrativas, incluyendo estados no activos cuando aplica.
    public async Task<ServiceResult<IEnumerable<CategoriaArancelariaSelectDto>>> ObtenerTodasAsync()
    {
        var categorias = await _unitOfWork.CategoriasArancelarias.Query(true)
            .OrderBy(c => c.Nombre)
            .Select(c => new CategoriaArancelariaSelectDto
            {
                Id = c.Id,
                Nombre = c.Nombre,
                Codigo = c.Codigo,
                PorcentajeArancel = c.PorcentajeArancel,
                AplicaITBIS = c.AplicaITBIS,
                PorcentajeITBIS = c.PorcentajeITBIS,
                AplicaImpuestoSelectivo = c.AplicaImpuestoSelectivo,
                PorcentajeImpuestoSelectivo = c.PorcentajeImpuestoSelectivo
            })
            .ToListAsync();

        return ServiceResult<IEnumerable<CategoriaArancelariaSelectDto>>.Ok(categorias);
    }

    // Convierte la entidad del dominio al DTO que se entrega a la capa web.
    private static CategoriaArancelariaSelectDto MapToSelectDto(CategoriaArancelaria categoria)
    {
        return new CategoriaArancelariaSelectDto
        {
            Id = categoria.Id,
            Nombre = categoria.Nombre,
            Codigo = categoria.Codigo,
            PorcentajeArancel = categoria.PorcentajeArancel,
            AplicaITBIS = categoria.AplicaITBIS,
            PorcentajeITBIS = categoria.PorcentajeITBIS,
            AplicaImpuestoSelectivo = categoria.AplicaImpuestoSelectivo,
            PorcentajeImpuestoSelectivo = categoria.PorcentajeImpuestoSelectivo
        };
    }
}
