using Application.Common;
using Application.DTOs.OrdenesImportacion;

namespace Application.Contracts;

// Define las operaciones de aplicacion para gestionar OrdenImportacion desde la capa web.
public interface IOrdenImportacionService
{
    Task<ServiceResult<OrdenImportacionSelectDto>> CrearAsync(OrdenImportacionCreateDto dto);
    Task<ServiceResult<OrdenImportacionSelectDto>> ActualizarAsync(OrdenImportacionEditDto dto);
    Task<ServiceResult> EliminarAsync(int id);
    Task<ServiceResult<OrdenImportacionSelectDto>> ObtenerPorIdAsync(int id);
    Task<ServiceResult<IEnumerable<OrdenImportacionSelectDto>>> ObtenerTodas();
    Task<ServiceResult> CancelarAsync(int id);
    Task<ServiceResult> CerrarAsync(int id);
    Task<bool> TieneProductosAsync(int id);
}
