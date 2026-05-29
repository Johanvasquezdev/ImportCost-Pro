using Application.DTOs.TasasCambio;
using Application.Contracts.Persistence;
using Application.contracts;

namespace Application.Services;

// Coordina la entrada de la capa de aplicacion para TasaCambio y delega la persistencia a contratos internos.
public class TasaCambioService : ITasaCambioService
{
    private readonly ITasaCambioRepository _repository;

    public TasaCambioService(ITasaCambioRepository repository)
    {
        _repository = repository;
    }

    public Task<ServiceResult<TasaCambioSelectDto>> CrearAsync(TasaCambioCreateDto dto) => _repository.CrearAsync(dto);
    public Task<ServiceResult<TasaCambioSelectDto>> ActualizarAsync(TasaCambioEditDto dto) => _repository.ActualizarAsync(dto);
    public Task<ServiceResult> EliminarAsync(int id) => _repository.EliminarAsync(id);
    public Task<ServiceResult<TasaCambioSelectDto>> ObtenerPorIdAsync(int id) => _repository.ObtenerPorIdAsync(id);
    public Task<ServiceResult<IEnumerable<TasaCambioSelectDto>>> ObtenerActivas() => _repository.ObtenerActivas();
    public Task<ServiceResult<TasaCambioSelectDto>> ObtenerTasaVigenteAsync(int monedaOrigenId, int monedaDestinoId, DateTime fecha) => _repository.ObtenerTasaVigenteAsync(monedaOrigenId, monedaDestinoId, fecha);
}
