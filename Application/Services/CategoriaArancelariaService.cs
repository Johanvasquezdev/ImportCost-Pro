using Application.DTOs.CategoriasArancelarias;
using Application.Contracts.Persistence;
using Application.contracts;

namespace Application.Services;

// Coordina la entrada de la capa de aplicacion para CategoriaArancelaria y delega la persistencia a contratos internos.
public class CategoriaArancelariaService : ICategoriaArancelariaService
{
    private readonly ICategoriaArancelariaRepository _repository;

    public CategoriaArancelariaService(ICategoriaArancelariaRepository repository)
    {
        _repository = repository;
    }

    public Task<ServiceResult<CategoriaArancelariaSelectDto>> CrearAsync(CategoriaArancelariaCreateDto dto) => _repository.CrearAsync(dto);
    public Task<ServiceResult<CategoriaArancelariaSelectDto>> ActualizarAsync(CategoriaArancelariaEditDto dto) => _repository.ActualizarAsync(dto);
    public Task<ServiceResult> EliminarAsync(int id) => _repository.EliminarAsync(id);
    public Task<ServiceResult<CategoriaArancelariaSelectDto>> ObtenerPorIdAsync(int id) => _repository.ObtenerPorIdAsync(id);
    public Task<ServiceResult<IEnumerable<CategoriaArancelariaSelectDto>>> ObtenerActivasAsync() => _repository.ObtenerActivasAsync();
    public Task<ServiceResult<IEnumerable<CategoriaArancelariaSelectDto>>> ObtenerTodasAsync() => _repository.ObtenerTodasAsync();
}
