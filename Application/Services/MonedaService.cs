using Application.DTOs.Monedas;
using Application.Contracts.Persistence;
using Application.contracts;

namespace Application.Services;

// Coordina la entrada de la capa de aplicacion para Moneda y delega la persistencia a contratos internos.
public class MonedaService : IMonedaService
{
    private readonly IMonedaRepository _repository;

    public MonedaService(IMonedaRepository repository)
    {
        _repository = repository;
    }

    public Task<ServiceResult<MonedaSelectDto>> CrearAsync(MonedaCreateDto dto) => _repository.CrearAsync(dto);
    public Task<ServiceResult<MonedaSelectDto>> ActualizarAsync(MonedaEditDto dto) => _repository.ActualizarAsync(dto);
    public Task<ServiceResult> EliminarAsync(int id) => _repository.EliminarAsync(id);
    public Task<ServiceResult<MonedaSelectDto>> ObtenerPorIdAsync(int id) => _repository.ObtenerPorIdAsync(id);
    public Task<ServiceResult<IEnumerable<MonedaSelectDto>>> ObtenerActivas() => _repository.ObtenerActivas();
    public Task<ServiceResult<IEnumerable<MonedaSelectDto>>> ObtenerTodas() => _repository.ObtenerTodas();
    public Task<ServiceResult<MonedaSelectDto>> ObtenerMonedaLocalAsync() => _repository.ObtenerMonedaLocalAsync();
}
