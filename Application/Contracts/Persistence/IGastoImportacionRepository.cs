using Application.Common;
using Application.DTOs.GastosImportacion;

namespace Application.Contracts.Persistence;

// Define las operaciones de persistencia requeridas para gestionar GastoImportacion desde la capa web.
public interface IGastoImportacionRepository
{
    Task<ServiceResult<GastoImportacionSelectDto>> AgregarAsync(int ordenId, GastoImportacionCreateDto dto);
    Task<ServiceResult<GastoImportacionSelectDto>> ActualizarAsync(GastoImportacionEditDto dto);
    Task<ServiceResult> EliminarAsync(int id);
    Task<ServiceResult<IEnumerable<GastoImportacionSelectDto>>> ObtenerPorOrdenAsync(int ordenId);
}
