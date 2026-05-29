using Application.DTOs.Paises;
using Application.Contracts.Persistence;
using Application.contracts;

namespace Application.Services;

// Coordina la entrada de la capa de aplicacion para Pais y delega la persistencia a contratos internos.
public class PaisService : IPaisService
{
    private readonly IPaisRepository _repository;

    public PaisService(IPaisRepository repository)
    {
        _repository = repository;
    }

    public Task<ServiceResult<PaisSelectDto>> CrearAsync(PaisCreateDto dto) => _repository.CrearAsync(dto);
    public Task<ServiceResult<PaisSelectDto>> ActualizarAsync(PaisEditDto dto) => _repository.ActualizarAsync(dto);
    public Task<ServiceResult> EliminarAsync(int id) => _repository.EliminarAsync(id);
    public Task<ServiceResult<PaisSelectDto>> ObtenerPorIdAsync(int id) => _repository.ObtenerPorIdAsync(id);
    public Task<ServiceResult<IEnumerable<PaisSelectDto>>> ObtenerActivosAsync() => _repository.ObtenerActivosAsync();
    public Task<ServiceResult<IEnumerable<PaisSelectDto>>> ObtenerTodosAsync() => _repository.ObtenerTodosAsync();
}
