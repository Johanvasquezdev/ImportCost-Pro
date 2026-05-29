using Application.DTOs.OrdenesImportacion;
using Application.Contracts.Persistence;
using Application.contracts;

namespace Application.Services;

// Coordina la entrada de la capa de aplicacion para OrdenImportacion y delega la persistencia a contratos internos.
public class OrdenImportacionService : IOrdenImportacionService
{
    private readonly IOrdenImportacionRepository _repository;

    public OrdenImportacionService(IOrdenImportacionRepository repository)
    {
        _repository = repository;
    }

    public Task<ServiceResult<OrdenImportacionSelectDto>> CrearAsync(OrdenImportacionCreateDto dto) => _repository.CrearAsync(dto);
    public Task<ServiceResult<OrdenImportacionSelectDto>> ActualizarAsync(OrdenImportacionEditDto dto) => _repository.ActualizarAsync(dto);
    public Task<ServiceResult> EliminarAsync(int id) => _repository.EliminarAsync(id);
    public Task<ServiceResult<OrdenImportacionSelectDto>> ObtenerPorIdAsync(int id) => _repository.ObtenerPorIdAsync(id);
    public Task<ServiceResult<IEnumerable<OrdenImportacionSelectDto>>> ObtenerTodas() => _repository.ObtenerTodas();
    public Task<ServiceResult> CancelarAsync(int id) => _repository.CancelarAsync(id);
    public Task<ServiceResult> CerrarAsync(int id) => _repository.CerrarAsync(id);
}
