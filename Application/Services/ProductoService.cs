using Application.DTOs.Productos;
using Application.Contracts.Persistence;
using Application.contracts;

namespace Application.Services;

// Coordina la entrada de la capa de aplicacion para Producto y delega la persistencia a contratos internos.
public class ProductoService : IProductoService
{
    private readonly IProductoRepository _repository;

    public ProductoService(IProductoRepository repository)
    {
        _repository = repository;
    }

    public Task<ServiceResult<ProductoSelectDto>> CrearAsync(ProductoCreateDto dto) => _repository.CrearAsync(dto);
    public Task<ServiceResult<ProductoSelectDto>> ActualizarAsync(ProductoEditDto dto) => _repository.ActualizarAsync(dto);
    public Task<ServiceResult> EliminarAsync(int id) => _repository.EliminarAsync(id);
    public Task<ServiceResult<ProductoSelectDto>> ObtenerPorIdAsync(int id) => _repository.ObtenerPorIdAsync(id);
    public Task<ServiceResult<IEnumerable<ProductoSelectDto>>> ObtenerActivosAsync() => _repository.ObtenerActivosAsync();
    public Task<ServiceResult<IEnumerable<ProductoSelectDto>>> ObtenerTodosAsync() => _repository.ObtenerTodosAsync();
}
