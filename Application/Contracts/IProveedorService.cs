using Application.Common;
using Application.DTOs.Proveedores;

namespace Application.Contracts;

// Define las operaciones de aplicacion para gestionar Proveedor desde la capa web.
public interface IProveedorService
{
    Task<ServiceResult<ProveedorSelectDto>> CrearAsync(ProveedorCreateDto dto);
    Task<ServiceResult<ProveedorSelectDto>> ActualizarAsync(ProveedorEditDto dto);
    Task<ServiceResult> EliminarAsync(int id);
    Task<ServiceResult<ProveedorSelectDto>> ObtenerPorIdAsync(int id);
    Task<ServiceResult<IEnumerable<ProveedorSelectDto>>> ObtenerActivosAsync();
    Task<ServiceResult<IEnumerable<ProveedorSelectDto>>> ObtenerTodosAsync();
    Task<bool> TieneOrdenesAsociadasAsync(int id);
}
