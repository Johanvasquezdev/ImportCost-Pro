using Application.Common;
using Application.DTOs.TasasCambio;

namespace Application.contracts;

// Define el contrato ITasaCambioService para exponer operaciones de esta capa.
public interface ITasaCambioService
{
    Task<ServiceResult<TasaCambioSelectDto>> CrearAsync(TasaCambioCreateDto dto);
    Task<ServiceResult<TasaCambioSelectDto>> ActualizarAsync(TasaCambioEditDto dto);
    Task<ServiceResult> EliminarAsync(int id);
    Task<ServiceResult<TasaCambioSelectDto>> ObtenerPorIdAsync(int id);
    Task<ServiceResult<IEnumerable<TasaCambioSelectDto>>> ObtenerActivas();
    Task<ServiceResult<TasaCambioSelectDto>> ObtenerTasaVigenteAsync(int monedaOrigenId, int monedaDestinoId, DateTime fecha);
}
