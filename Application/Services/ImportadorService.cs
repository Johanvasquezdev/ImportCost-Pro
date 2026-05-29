using Application.DTOs.Importadores;
using Application.Contracts.Persistence;
using Application.contracts;

namespace Application.Services;

// Coordina la entrada de la capa de aplicacion para Importador y delega la persistencia a contratos internos.
public class ImportadorService : IImportadorService
{
    private readonly IImportadorRepository _repository;

    public ImportadorService(IImportadorRepository repository)
    {
        _repository = repository;
    }

    public Task<ServiceResult<ImportadorSelectDto>> CrearAsync(ImportadorCreateDto dto) => _repository.CrearAsync(dto);
    public Task<ServiceResult<ImportadorSelectDto>> ActualizarAsync(ImportadorEditDto dto) => _repository.ActualizarAsync(dto);
    public Task<ServiceResult> EliminarAsync(int id) => _repository.EliminarAsync(id);
    public Task<ServiceResult<ImportadorSelectDto>> ObtenerPorIdAsync(int id) => _repository.ObtenerPorIdAsync(id);
    public Task<ServiceResult<IEnumerable<ImportadorSelectDto>>> ObtenerActivosAsync() => _repository.ObtenerActivosAsync();
    public Task<ServiceResult<IEnumerable<ImportadorSelectDto>>> ObtenerTodosAsync() => _repository.ObtenerTodosAsync();
}
