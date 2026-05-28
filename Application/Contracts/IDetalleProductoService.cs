using Application.Common;
using Application.DTOs.DetalleProductos;

namespace Application.contracts;

// Define el contrato IDetalleProductoService para exponer operaciones de esta capa.
public interface IDetalleProductoService
{
    Task<ServiceResult<DetalleProductoSelectDto>> AgregarAsync(int ordenId, DetalleProductoCreateDto dto);
    Task<ServiceResult<DetalleProductoSelectDto>> ActualizarAsync(DetalleProductoEditDto dto);
    Task<ServiceResult> EliminarAsync(int id);
    Task<ServiceResult<IEnumerable<DetalleProductoSelectDto>>> ObtenerPorOrdenAsync(int ordenId);
}
