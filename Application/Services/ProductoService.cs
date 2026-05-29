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
}
