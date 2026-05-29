using Application.DTOs.DetalleProductos;
using Application.Contracts.Persistence;
using Application.contracts;

namespace Application.Services;

// Coordina la entrada de la capa de aplicacion para DetalleProducto y delega la persistencia a contratos internos.
public class DetalleProductoService : IDetalleProductoService
{
    private readonly IDetalleProductoRepository _repository;

    public DetalleProductoService(IDetalleProductoRepository repository)
    {
        _repository = repository;
    }

    public Task<ServiceResult<DetalleProductoSelectDto>> AgregarAsync(int ordenId, DetalleProductoCreateDto dto) => _repository.AgregarAsync(ordenId, dto);
    public Task<ServiceResult<DetalleProductoSelectDto>> ActualizarAsync(DetalleProductoEditDto dto) => _repository.ActualizarAsync(dto);
    public Task<ServiceResult> EliminarAsync(int id) => _repository.EliminarAsync(id);
    public Task<ServiceResult<IEnumerable<DetalleProductoSelectDto>>> ObtenerPorOrdenAsync(int ordenId) => _repository.ObtenerPorOrdenAsync(ordenId);
}
