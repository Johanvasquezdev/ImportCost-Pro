using Application.Common;
using Application.DTOs.Importadores;

namespace Application.Contracts;

// Define las operaciones de aplicacion para gestionar Importador desde la capa web.
public interface IImportadorService
{
    Task<ServiceResult<ImportadorSelectDto>> CrearAsync(ImportadorCreateDto dto);
    Task<ServiceResult<ImportadorSelectDto>> ActualizarAsync(ImportadorEditDto dto);
    Task<ServiceResult> EliminarAsync(int id);
    Task<ServiceResult<ImportadorSelectDto>> ObtenerPorIdAsync(int id);
    Task<ServiceResult<IEnumerable<ImportadorSelectDto>>> ObtenerActivosAsync();
    Task<ServiceResult<IEnumerable<ImportadorSelectDto>>> ObtenerTodosAsync();
    Task<bool> TieneOrdenesAsociadasAsync(int id);
}
