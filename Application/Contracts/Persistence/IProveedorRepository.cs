using Application.Common;
using Application.DTOs.Proveedores;

namespace Application.Contracts.Persistence;

// Define las operaciones de persistencia requeridas para gestionar Proveedor desde la capa web.
public interface IProveedorRepository
{
    Task<ServiceResult<ProveedorSelectDto>> CrearAsync(ProveedorCreateDto dto);
    Task<ServiceResult<ProveedorSelectDto>> ActualizarAsync(ProveedorEditDto dto);
    Task<ServiceResult> EliminarAsync(int id);
    Task<ServiceResult<ProveedorSelectDto>> ObtenerPorIdAsync(int id);
    Task<ServiceResult<IEnumerable<ProveedorSelectDto>>> ObtenerActivosAsync();
    Task<ServiceResult<IEnumerable<ProveedorSelectDto>>> ObtenerTodosAsync();
}
