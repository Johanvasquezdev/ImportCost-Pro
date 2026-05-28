using Application.Common;
using Application.DTOs.GastosImportacion;

namespace Application.contracts;

// Define el contrato IGastoImportacionService para exponer operaciones de esta capa.
public interface IGastoImportacionService
{
    Task<ServiceResult<GastoImportacionSelectDto>> AgregarAsync(int ordenId, GastoImportacionCreateDto dto);
    Task<ServiceResult<GastoImportacionSelectDto>> ActualizarAsync(GastoImportacionEditDto dto);
    Task<ServiceResult> EliminarAsync(int id);
    Task<ServiceResult<IEnumerable<GastoImportacionSelectDto>>> ObtenerPorOrdenAsync(int ordenId);
}
