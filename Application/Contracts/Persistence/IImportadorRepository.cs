using Application.Common;
using Application.DTOs.Importadores;

namespace Application.Contracts.Persistence;

// Define las operaciones de persistencia requeridas para gestionar Importador desde la capa web.
public interface IImportadorRepository
{
    Task<ServiceResult<ImportadorSelectDto>> CrearAsync(ImportadorCreateDto dto);
    Task<ServiceResult<ImportadorSelectDto>> ActualizarAsync(ImportadorEditDto dto);
    Task<ServiceResult> EliminarAsync(int id);
    Task<ServiceResult<ImportadorSelectDto>> ObtenerPorIdAsync(int id);
    Task<ServiceResult<IEnumerable<ImportadorSelectDto>>> ObtenerActivosAsync();
    Task<ServiceResult<IEnumerable<ImportadorSelectDto>>> ObtenerTodosAsync();
}
