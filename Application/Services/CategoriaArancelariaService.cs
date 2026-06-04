using Application.Contracts;
using Application.DTOs.CategoriasArancelarias;
using Persistence.Entities;
using Persistence.Repositories.Interfaces;

namespace Application.Services;

public class CategoriaArancelariaService : ICategoriaArancelariaService
{
    private readonly ICategoriaArancelariaRepository _repository;

    public CategoriaArancelariaService(ICategoriaArancelariaRepository repository)
    {
        _repository = repository;
    }

    public async Task<ServiceResult<CategoriaArancelariaSelectDto>> CrearAsync(CategoriaArancelariaCreateDto dto)
    {
        var validation = ServiceValidation.ValidateDto<CategoriaArancelariaSelectDto>(dto) ??
            ValidateCategoria(dto?.Nombre, dto?.Codigo, dto?.PorcentajeArancel ?? 0, dto?.PorcentajeITBIS ?? 0, dto?.PorcentajeImpuestoSelectivo ?? 0);
        if (validation is not null)
        {
            return validation;
        }

        var codigo = dto!.Codigo.Trim();
        if (await _repository.ExistsCodigoAsync(codigo))
        {
            return ServiceResult<CategoriaArancelariaSelectDto>.Fail("Ya existe una categoria arancelaria con este codigo.");
        }

        var categoria = new CategoriaArancelaria
        {
            Nombre = dto.Nombre.Trim(),
            Codigo = codigo,
            PorcentajeArancel = dto.PorcentajeArancel,
            AplicaITBIS = dto.AplicaITBIS,
            PorcentajeITBIS = dto.PorcentajeITBIS,
            AplicaImpuestoSelectivo = dto.AplicaImpuestoSelectivo,
            PorcentajeImpuestoSelectivo = dto.PorcentajeImpuestoSelectivo,
            Activa = dto.Activa
        };

        await _repository.AddAsync(categoria);
        await _repository.SaveChangesAsync();
        return ServiceResult<CategoriaArancelariaSelectDto>.Ok(MapToDto(categoria));
    }

    public async Task<ServiceResult<CategoriaArancelariaSelectDto>> ActualizarAsync(CategoriaArancelariaEditDto dto)
    {
        var validation = ServiceValidation.ValidateDto<CategoriaArancelariaSelectDto>(dto) ??
            ServiceValidation.ValidateId<CategoriaArancelariaSelectDto>(dto?.Id ?? 0, "categoria arancelaria") ??
            ValidateCategoria(dto?.Nombre, dto?.Codigo, dto?.PorcentajeArancel ?? 0, dto?.PorcentajeITBIS ?? 0, dto?.PorcentajeImpuestoSelectivo ?? 0);
        if (validation is not null)
        {
            return validation;
        }

        var categoria = await _repository.GetByIdAsync(dto!.Id);
        if (categoria is null)
        {
            return ServiceResult<CategoriaArancelariaSelectDto>.Fail("Categoria arancelaria no encontrada.");
        }

        var codigo = dto.Codigo.Trim();
        if (await _repository.ExistsCodigoAsync(codigo, dto.Id))
        {
            return ServiceResult<CategoriaArancelariaSelectDto>.Fail("Ya existe una categoria arancelaria con este codigo.");
        }

        var estaEnUso = await _repository.HasProductsAsync(dto.Id);
        var cambioFiscal =
            categoria.PorcentajeArancel != dto.PorcentajeArancel ||
            categoria.AplicaITBIS != dto.AplicaITBIS ||
            categoria.PorcentajeITBIS != dto.PorcentajeITBIS ||
            categoria.AplicaImpuestoSelectivo != dto.AplicaImpuestoSelectivo ||
            categoria.PorcentajeImpuestoSelectivo != dto.PorcentajeImpuestoSelectivo;

        if (estaEnUso && cambioFiscal)
        {
            return ServiceResult<CategoriaArancelariaSelectDto>.Fail("No se pueden modificar campos fiscales de una categoria que ya esta siendo utilizada.");
        }

        categoria.Nombre = dto.Nombre.Trim();
        categoria.Codigo = codigo;
        categoria.Activa = dto.Activa;

        if (!estaEnUso)
        {
            categoria.PorcentajeArancel = dto.PorcentajeArancel;
            categoria.AplicaITBIS = dto.AplicaITBIS;
            categoria.PorcentajeITBIS = dto.PorcentajeITBIS;
            categoria.AplicaImpuestoSelectivo = dto.AplicaImpuestoSelectivo;
            categoria.PorcentajeImpuestoSelectivo = dto.PorcentajeImpuestoSelectivo;
        }

        _repository.Update(categoria);
        await _repository.SaveChangesAsync();
        return ServiceResult<CategoriaArancelariaSelectDto>.Ok(MapToDto(categoria));
    }

    public async Task<ServiceResult> EliminarAsync(int id)
    {
        var validation = ServiceValidation.ValidateId(id, "categoria arancelaria");
        if (validation is not null)
        {
            return validation;
        }

        var categoria = await _repository.GetByIdAsync(id);
        if (categoria is null)
        {
            return ServiceResult.Fail("Categoria arancelaria no encontrada.");
        }

        if (await _repository.HasProductsAsync(id))
        {
            return ServiceResult.Fail("No se puede eliminar esta categoria porque esta asociada a productos. Cambie su estado a inactiva.");
        }

        _repository.Remove(categoria);
        await _repository.SaveChangesAsync();
        return ServiceResult.Ok();
    }

    public async Task<ServiceResult<CategoriaArancelariaSelectDto>> ObtenerPorIdAsync(int id)
    {
        var validation = ServiceValidation.ValidateId<CategoriaArancelariaSelectDto>(id, "categoria arancelaria");
        if (validation is not null)
        {
            return validation;
        }

        var categoria = await _repository.GetByIdAsync(id);
        return categoria is null
            ? ServiceResult<CategoriaArancelariaSelectDto>.Fail("Categoria arancelaria no encontrada.")
            : ServiceResult<CategoriaArancelariaSelectDto>.Ok(MapToDto(categoria));
    }

    public Task<bool> TieneProductosAsync(int id) => _repository.HasProductsAsync(id);

    public async Task<ServiceResult<IEnumerable<CategoriaArancelariaSelectDto>>> ObtenerActivasAsync() =>
        ServiceResult<IEnumerable<CategoriaArancelariaSelectDto>>.Ok((await _repository.GetActiveAsync()).Select(MapToDto));

    public async Task<ServiceResult<IEnumerable<CategoriaArancelariaSelectDto>>> ObtenerTodasAsync() =>
        ServiceResult<IEnumerable<CategoriaArancelariaSelectDto>>.Ok((await _repository.GetAllAsync()).Select(MapToDto));

    private static ServiceResult<CategoriaArancelariaSelectDto>? ValidateCategoria(string? nombre, string? codigo, decimal arancel, decimal itbis, decimal selectivo) =>
        ServiceValidation.ValidateRequiredString<CategoriaArancelariaSelectDto>(nombre, "El nombre") ??
        ServiceValidation.ValidateMaxLength<CategoriaArancelariaSelectDto>(nombre, 150, "El nombre") ??
        ServiceValidation.ValidateRequiredString<CategoriaArancelariaSelectDto>(codigo, "El codigo") ??
        ServiceValidation.ValidateMaxLength<CategoriaArancelariaSelectDto>(codigo, 30, "El codigo") ??
        ServiceValidation.ValidatePercentage<CategoriaArancelariaSelectDto>(arancel, "El porcentaje de arancel") ??
        ServiceValidation.ValidatePercentage<CategoriaArancelariaSelectDto>(itbis, "El porcentaje de ITBIS") ??
        ServiceValidation.ValidatePercentage<CategoriaArancelariaSelectDto>(selectivo, "El porcentaje de impuesto selectivo");

    private static CategoriaArancelariaSelectDto MapToDto(CategoriaArancelaria categoria) => new()
    {
        Id = categoria.Id,
        Nombre = categoria.Nombre,
        Codigo = categoria.Codigo,
        PorcentajeArancel = categoria.PorcentajeArancel,
        AplicaITBIS = categoria.AplicaITBIS,
        PorcentajeITBIS = categoria.PorcentajeITBIS,
        AplicaImpuestoSelectivo = categoria.AplicaImpuestoSelectivo,
        PorcentajeImpuestoSelectivo = categoria.PorcentajeImpuestoSelectivo,
<<<<<<< HEAD
        Activa = categoria.Activa,
=======
        Activa = categoria.Activa
>>>>>>> 0cd4a361a59c79b9923fcb92b185b24e9755e6c7
    };
}
