using Application.DTOs.Proveedores;
using Application.Contracts.Persistence;
using Application.contracts;

namespace Application.Services;

// Coordina la entrada de la capa de aplicacion para Proveedor y delega la persistencia a contratos internos.
public class ProveedorService : IProveedorService
{
    private readonly IProveedorRepository _repository;

    public ProveedorService(IProveedorRepository repository)
    {
        _repository = repository;
    }

    public Task<ServiceResult<ProveedorSelectDto>> CrearAsync(ProveedorCreateDto dto) => _repository.CrearAsync(dto);
    public Task<ServiceResult<ProveedorSelectDto>> ActualizarAsync(ProveedorEditDto dto) => _repository.ActualizarAsync(dto);
    public Task<ServiceResult> EliminarAsync(int id) => _repository.EliminarAsync(id);
    public Task<ServiceResult<ProveedorSelectDto>> ObtenerPorIdAsync(int id) => _repository.ObtenerPorIdAsync(id);
    public Task<ServiceResult<IEnumerable<ProveedorSelectDto>>> ObtenerActivosAsync() => _repository.ObtenerActivosAsync();
    public Task<ServiceResult<IEnumerable<ProveedorSelectDto>>> ObtenerTodosAsync() => _repository.ObtenerTodosAsync();
}
