using Application.Common;
using Application.DTOs.Monedas;

namespace Application.Contracts.Persistence;

// Define las operaciones de persistencia requeridas para gestionar Moneda desde la capa web.
public interface IMonedaRepository
{
    Task<ServiceResult<MonedaSelectDto>> CrearAsync(MonedaCreateDto dto);
    Task<ServiceResult<MonedaSelectDto>> ActualizarAsync(MonedaEditDto dto);
    Task<ServiceResult> EliminarAsync(int id);
    Task<ServiceResult<MonedaSelectDto>> ObtenerPorIdAsync(int id);
    Task<ServiceResult<IEnumerable<MonedaSelectDto>>> ObtenerActivas();
    Task<ServiceResult<IEnumerable<MonedaSelectDto>>> ObtenerTodas();
    Task<ServiceResult<MonedaSelectDto>> ObtenerMonedaLocalAsync();
}
