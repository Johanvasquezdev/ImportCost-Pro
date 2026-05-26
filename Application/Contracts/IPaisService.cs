using Application.Common;
using Application.DTOs.Paises;

namespace Application.contracts;

public interface IPaisService
{
    Task<ServiceResult<PaisSelectDto>> CrearAsync(PaisCreateDto dto);
    Task<ServiceResult<PaisSelectDto>> ActualizarAsync(PaisEditDto dto);
    Task<ServiceResult> EliminarAsync(int id);
    Task<ServiceResult<PaisSelectDto>> ObtenerPorIdAsync(int id);
    Task<ServiceResult<IEnumerable<PaisSelectDto>>> ObtenerActivosAsync();
    Task<ServiceResult<IEnumerable<PaisSelectDto>>> ObtenerTodosAsync();
}