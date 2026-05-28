using Application.Common;
using Application.DTOs.OrdenesImportacion;

namespace Application.contracts;

// Define el contrato IOrdenImportacionService para exponer operaciones de esta capa.
public interface IOrdenImportacionService
{
    Task<ServiceResult<OrdenImportacionSelectDto>> CrearAsync(OrdenImportacionCreateDto dto);
    Task<ServiceResult<OrdenImportacionSelectDto>> ActualizarAsync(OrdenImportacionEditDto dto);
    Task<ServiceResult> EliminarAsync(int id);
    Task<ServiceResult<OrdenImportacionSelectDto>> ObtenerPorIdAsync(int id);
    Task<ServiceResult<IEnumerable<OrdenImportacionSelectDto>>> ObtenerTodas();
    Task<ServiceResult> CancelarAsync(int id);
    Task<ServiceResult> CerrarAsync(int id);
}
