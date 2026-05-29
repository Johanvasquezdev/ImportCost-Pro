using Application.Common;
using Application.DTOs.Productos;

namespace Application.Contracts.Persistence;

// Define las operaciones de persistencia requeridas para gestionar Producto desde la capa web.
public interface IProductoRepository
{
    Task<ServiceResult<ProductoSelectDto>> CrearAsync(ProductoCreateDto dto);
    Task<ServiceResult<ProductoSelectDto>> ActualizarAsync(ProductoEditDto dto);
    Task<ServiceResult> EliminarAsync(int id);
    Task<ServiceResult<ProductoSelectDto>> ObtenerPorIdAsync(int id);
    Task<ServiceResult<IEnumerable<ProductoSelectDto>>> ObtenerActivosAsync();
    Task<ServiceResult<IEnumerable<ProductoSelectDto>>> ObtenerTodosAsync();
}
