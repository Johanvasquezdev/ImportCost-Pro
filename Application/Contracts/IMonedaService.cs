using Application.Common;
using Application.DTOs.Monedas;

namespace Application.Contracts;

// Define las operaciones de aplicacion para gestionar Moneda desde la capa web.
public interface IMonedaService
{
    Task<ServiceResult<MonedaSelectDto>> CrearAsync(MonedaCreateDto dto);
    Task<ServiceResult<MonedaSelectDto>> ActualizarAsync(MonedaEditDto dto);
    Task<ServiceResult> EliminarAsync(int id);
    Task<ServiceResult<MonedaSelectDto>> ObtenerPorIdAsync(int id);
    Task<ServiceResult<IEnumerable<MonedaSelectDto>>> ObtenerActivas();
    Task<ServiceResult<IEnumerable<MonedaSelectDto>>> ObtenerActivasAsync();
    Task<ServiceResult<IEnumerable<MonedaSelectDto>>> ObtenerTodas();
    Task<ServiceResult<MonedaSelectDto>> ObtenerMonedaLocalAsync();
    Task<bool> TieneOrdenesAsociadasAsync(int id);
}
