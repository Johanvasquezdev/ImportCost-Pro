using Application.DTOs.Productos;
using Application.Interfaces;
using Application.Contracts;

namespace Application.Services;

// Coordina las validaciones de aplicacion para Producto antes de delegar la persistencia.
public class ProductoService : IProductoService
{
    private readonly IProductoRepository _repository;

    public ProductoService(IProductoRepository repository)
    {
        _repository = repository;
    }

    // Valida catalogo, dimensiones y categoria requerida antes de crear el producto.
    public Task<ServiceResult<ProductoSelectDto>> CrearAsync(ProductoCreateDto dto)
    {
        var validation = ServiceValidation.ValidateDto<ProductoSelectDto>(dto);
        if (validation is not null)
        {
            return Task.FromResult(validation);
        }

        validation = ValidateProducto(dto.Nombre, dto.Codigo, dto.Descripcion, dto.CategoriaArancelariaId, dto.Peso, dto.Largo, dto.Ancho, dto.Alto, dto.UnidadMedida);
        return validation is not null ? Task.FromResult(validation) : _repository.CrearAsync(dto);
    }

    // Valida el identificador, dimensiones y categoria requerida antes de actualizar el producto.
    public Task<ServiceResult<ProductoSelectDto>> ActualizarAsync(ProductoEditDto dto)
    {
        if (dto is null)
        {
            return Task.FromResult(ServiceResult<ProductoSelectDto>.Fail("Los datos recibidos son requeridos."));
        }

        var validation = ServiceValidation.ValidateId<ProductoSelectDto>(dto.Id, "producto") ??
            ServiceValidation.ValidateDto<ProductoSelectDto>(dto);
        if (validation is not null)
        {
            return Task.FromResult(validation);
        }

        validation = ValidateProducto(dto.Nombre, dto.Codigo, dto.Descripcion, dto.CategoriaArancelariaId, dto.Peso, dto.Largo, dto.Ancho, dto.Alto, dto.UnidadMedida);
        return validation is not null ? Task.FromResult(validation) : _repository.ActualizarAsync(dto);
    }

    // Valida que el producto solicitado sea valido antes de eliminarlo.
    public Task<ServiceResult> EliminarAsync(int id)
    {
        var validation = ServiceValidation.ValidateId(id, "producto");
        return validation is not null ? Task.FromResult(validation) : _repository.EliminarAsync(id);
    }

    // Valida que el producto solicitado sea valido antes de consultarlo.
    public Task<ServiceResult<ProductoSelectDto>> ObtenerPorIdAsync(int id)
    {
        var validation = ServiceValidation.ValidateId<ProductoSelectDto>(id, "producto");
        return validation is not null ? Task.FromResult(validation) : _repository.ObtenerPorIdAsync(id);
    }

    public Task<ServiceResult<IEnumerable<ProductoSelectDto>>> ObtenerActivosAsync() => _repository.ObtenerActivosAsync();
    public Task<ServiceResult<IEnumerable<ProductoSelectDto>>> ObtenerTodosAsync() => _repository.ObtenerTodosAsync();

    // Valida datos de catalogo, categoria, dimensiones y unidad de medida antes de persistir el producto.
    private static ServiceResult<ProductoSelectDto>? ValidateProducto(string nombre, string codigo, string? descripcion, int categoriaArancelariaId, decimal peso, decimal? largo, decimal? ancho, decimal? alto, UnidadMedida unidadMedida)
    {
        if (!Enum.IsDefined(unidadMedida))
        {
            return ServiceResult<ProductoSelectDto>.Fail("La unidad de medida seleccionada no es valida.");
        }

        return ServiceValidation.ValidateRequiredString<ProductoSelectDto>(nombre, "El nombre del producto") ??
            ServiceValidation.ValidateMaxLength<ProductoSelectDto>(nombre, 200, "El nombre del producto") ??
            ServiceValidation.ValidateRequiredString<ProductoSelectDto>(codigo, "El codigo o referencia") ??
            ServiceValidation.ValidateMaxLength<ProductoSelectDto>(codigo, 50, "El codigo o referencia") ??
            ServiceValidation.ValidateMaxLength<ProductoSelectDto>(descripcion, 500, "La descripcion") ??
            ServiceValidation.ValidateId<ProductoSelectDto>(categoriaArancelariaId, "categoria arancelaria") ??
            ServiceValidation.ValidateNonNegative<ProductoSelectDto>(peso, "El peso") ??
            ServiceValidation.ValidateNonNegative<ProductoSelectDto>(largo, "El largo") ??
            ServiceValidation.ValidateNonNegative<ProductoSelectDto>(ancho, "El ancho") ??
            ServiceValidation.ValidateNonNegative<ProductoSelectDto>(alto, "El alto");
    }
}
