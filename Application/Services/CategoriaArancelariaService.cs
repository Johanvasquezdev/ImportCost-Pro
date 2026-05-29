using Application.DTOs.CategoriasArancelarias;
using Application.Interfaces;
using Application.Contracts;

namespace Application.Services;

// Coordina las validaciones de aplicacion para CategoriaArancelaria antes de delegar la persistencia.
public class CategoriaArancelariaService : ICategoriaArancelariaService
{
    private readonly ICategoriaArancelariaRepository _repository;

    public CategoriaArancelariaService(ICategoriaArancelariaRepository repository)
    {
        _repository = repository;
    }

    // Valida porcentajes e informacion fiscal antes de crear la categoria.
    public Task<ServiceResult<CategoriaArancelariaSelectDto>> CrearAsync(CategoriaArancelariaCreateDto dto)
    {
        var validation = ServiceValidation.ValidateDto<CategoriaArancelariaSelectDto>(dto);
        if (validation is not null)
        {
            return Task.FromResult(validation);
        }

        validation = ValidateCategoria(dto.Nombre, dto.Codigo, dto.PorcentajeArancel, dto.PorcentajeITBIS, dto.PorcentajeImpuestoSelectivo);
        return validation is not null ? Task.FromResult(validation) : _repository.CrearAsync(dto);
    }

    // Valida el identificador, porcentajes e informacion fiscal antes de actualizar la categoria.
    public Task<ServiceResult<CategoriaArancelariaSelectDto>> ActualizarAsync(CategoriaArancelariaEditDto dto)
    {
        if (dto is null)
        {
            return Task.FromResult(ServiceResult<CategoriaArancelariaSelectDto>.Fail("Los datos recibidos son requeridos."));
        }

        var validation = ServiceValidation.ValidateId<CategoriaArancelariaSelectDto>(dto.Id, "categoria arancelaria") ??
            ServiceValidation.ValidateDto<CategoriaArancelariaSelectDto>(dto);
        validation ??= ValidateCategoria(dto.Nombre, dto.Codigo, dto.PorcentajeArancel, dto.PorcentajeITBIS, dto.PorcentajeImpuestoSelectivo);

        return validation is not null ? Task.FromResult(validation) : _repository.ActualizarAsync(dto);
    }

    // Valida que la categoria solicitada sea valida antes de eliminarla.
    public Task<ServiceResult> EliminarAsync(int id)
    {
        var validation = ServiceValidation.ValidateId(id, "categoria arancelaria");
        return validation is not null ? Task.FromResult(validation) : _repository.EliminarAsync(id);
    }

    // Valida que la categoria solicitada sea valida antes de consultarla.
    public Task<ServiceResult<CategoriaArancelariaSelectDto>> ObtenerPorIdAsync(int id)
    {
        var validation = ServiceValidation.ValidateId<CategoriaArancelariaSelectDto>(id, "categoria arancelaria");
        return validation is not null ? Task.FromResult(validation) : _repository.ObtenerPorIdAsync(id);
    }

    public Task<ServiceResult<IEnumerable<CategoriaArancelariaSelectDto>>> ObtenerActivasAsync() => _repository.ObtenerActivasAsync();
    public Task<ServiceResult<IEnumerable<CategoriaArancelariaSelectDto>>> ObtenerTodasAsync() => _repository.ObtenerTodasAsync();

    // Valida descripcion, codigo y porcentajes fiscales visibles antes de enviarlos a persistencia.
    private static ServiceResult<CategoriaArancelariaSelectDto>? ValidateCategoria(string nombre, string codigo, decimal arancel, decimal itbis, decimal selectivo)
    {
        return ServiceValidation.ValidateRequiredString<CategoriaArancelariaSelectDto>(nombre, "El nombre") ??
            ServiceValidation.ValidateMaxLength<CategoriaArancelariaSelectDto>(nombre, 150, "El nombre") ??
            ServiceValidation.ValidateRequiredString<CategoriaArancelariaSelectDto>(codigo, "El codigo") ??
            ServiceValidation.ValidateMaxLength<CategoriaArancelariaSelectDto>(codigo, 30, "El codigo") ??
            ServiceValidation.ValidatePercentage<CategoriaArancelariaSelectDto>(arancel, "El porcentaje de arancel") ??
            ServiceValidation.ValidatePercentage<CategoriaArancelariaSelectDto>(itbis, "El porcentaje de ITBIS") ??
            ServiceValidation.ValidatePercentage<CategoriaArancelariaSelectDto>(selectivo, "El porcentaje de impuesto selectivo");
    }
}
