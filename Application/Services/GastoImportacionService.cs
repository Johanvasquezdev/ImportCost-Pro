using Application.DTOs.GastosImportacion;
using Application.Contracts.Persistence;
using Application.contracts;

namespace Application.Services;

// Coordina la entrada de la capa de aplicacion para GastoImportacion y delega la persistencia a contratos internos.
public class GastoImportacionService : IGastoImportacionService
{
    private readonly IGastoImportacionRepository _repository;

    public GastoImportacionService(IGastoImportacionRepository repository)
    {
        _repository = repository;
    }

    public Task<ServiceResult<GastoImportacionSelectDto>> AgregarAsync(int ordenId, GastoImportacionCreateDto dto) => _repository.AgregarAsync(ordenId, dto);
    public Task<ServiceResult<GastoImportacionSelectDto>> ActualizarAsync(GastoImportacionEditDto dto) => _repository.ActualizarAsync(dto);
    public Task<ServiceResult> EliminarAsync(int id) => _repository.EliminarAsync(id);
    public Task<ServiceResult<IEnumerable<GastoImportacionSelectDto>>> ObtenerPorOrdenAsync(int ordenId) => _repository.ObtenerPorOrdenAsync(ordenId);
}
