using Application.Common;
using Application.DTOs.Productos;

namespace Application.contracts;

// Define el contrato IProductoService para exponer operaciones de esta capa.
public interface IProductoService
{
    Task<ServiceResult<ProductoSelectDto>> CrearAsync(ProductoCreateDto dto);
    Task<ServiceResult<ProductoSelectDto>> ActualizarAsync(ProductoEditDto dto);
    Task<ServiceResult> EliminarAsync(int id);
    Task<ServiceResult<ProductoSelectDto>> ObtenerPorIdAsync(int id);
    Task<ServiceResult<IEnumerable<ProductoSelectDto>>> ObtenerActivosAsync();
    Task<ServiceResult<IEnumerable<ProductoSelectDto>>> ObtenerTodosAsync();
}
