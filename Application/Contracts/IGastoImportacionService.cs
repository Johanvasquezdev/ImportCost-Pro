using Application.DTOs.GastosImportacion;

namespace Application.Contracts;

// Define las operaciones de aplicacion para gestionar GastoImportacion desde la capa web.
public interface IGastoImportacionService
{
    Task<ServiceResult<GastoImportacionSelectDto>> AgregarAsync(GastoImportacionCreateDto dto);
    Task<ServiceResult<GastoImportacionSelectDto>> AgregarAsync(int ordenId, GastoImportacionCreateDto dto);
    Task<ServiceResult<GastoImportacionSelectDto>> ActualizarAsync(GastoImportacionEditDto dto);
    Task<ServiceResult> EliminarAsync(int id);
    Task<ServiceResult<GastoImportacionSelectDto>> ObtenerPorIdAsync(int id);
    Task<ServiceResult<IEnumerable<GastoImportacionSelectDto>>> ObtenerPorOrdenAsync(int ordenId);

    Task<ServiceResult<IEnumerable<GastoImportacionSelectDto>>> ObtenerTodosAsync();

}
