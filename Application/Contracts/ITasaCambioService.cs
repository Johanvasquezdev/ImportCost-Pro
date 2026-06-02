using Application.Common;
using Application.DTOs.TasasCambio;

namespace Application.Contracts;

// Define las operaciones de aplicacion para gestionar TasaCambio desde la capa web.
public interface ITasaCambioService
{
    Task<ServiceResult<TasaCambioSelectDto>> CrearAsync(TasaCambioCreateDto dto);
    Task<ServiceResult<TasaCambioSelectDto>> ActualizarAsync(TasaCambioEditDto dto);
    Task<ServiceResult> EliminarAsync(int id);
    Task<ServiceResult<TasaCambioSelectDto>> ObtenerPorIdAsync(int id);
    Task<ServiceResult<IEnumerable<TasaCambioSelectDto>>> ObtenerActivas();
    Task<ServiceResult<IEnumerable<TasaCambioSelectDto>>> ObtenerTodas();
    Task<ServiceResult<TasaCambioSelectDto>> ObtenerTasaVigenteAsync(int monedaOrigenId, int monedaDestinoId, DateTime fecha);
}
