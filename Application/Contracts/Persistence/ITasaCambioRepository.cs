using Application.Common;
using Application.DTOs.TasasCambio;

namespace Application.Contracts.Persistence;

// Define las operaciones de persistencia requeridas para gestionar TasaCambio desde la capa web.
public interface ITasaCambioRepository
{
    Task<ServiceResult<TasaCambioSelectDto>> CrearAsync(TasaCambioCreateDto dto);
    Task<ServiceResult<TasaCambioSelectDto>> ActualizarAsync(TasaCambioEditDto dto);
    Task<ServiceResult> EliminarAsync(int id);
    Task<ServiceResult<TasaCambioSelectDto>> ObtenerPorIdAsync(int id);
    Task<ServiceResult<IEnumerable<TasaCambioSelectDto>>> ObtenerActivas();
    Task<ServiceResult<TasaCambioSelectDto>> ObtenerTasaVigenteAsync(int monedaOrigenId, int monedaDestinoId, DateTime fecha);
}
