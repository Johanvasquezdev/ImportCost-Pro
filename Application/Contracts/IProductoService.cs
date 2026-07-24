using Application.Common;
using Application.DTOs.Productos;

namespace Application.Contracts;

public interface IProductoService
{
    Task<ServiceResult<ProductoSelectDto>> CrearAsync(ProductoCreateDto dto);
    Task<ServiceResult<ProductoSelectDto>> ActualizarAsync(ProductoEditDto dto);
    Task<ServiceResult> EliminarAsync(int id);
    Task<bool> TieneOrdenesAsync(int id);
    Task<ServiceResult<ProductoSelectDto>> ObtenerPorIdAsync(int id);
    Task<ServiceResult<IEnumerable<ProductoSelectDto>>> ObtenerActivosAsync();
    Task<ServiceResult<IEnumerable<ProductoSelectDto>>> ObtenerTodosAsync();
}
