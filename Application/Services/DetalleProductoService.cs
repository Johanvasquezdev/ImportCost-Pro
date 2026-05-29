using Application.DTOs.DetalleProductos;
using Application.Interfaces;
using Application.Contracts;

namespace Application.Services;

// Coordina las validaciones de aplicacion para DetalleProducto antes de delegar la persistencia.
public class DetalleProductoService : IDetalleProductoService
{
    private readonly IDetalleProductoRepository _repository;

    public DetalleProductoService(IDetalleProductoRepository repository)
    {
        _repository = repository;
    }

    // Valida la orden y el detalle de producto antes de agregarlo a una orden abierta.
    public Task<ServiceResult<DetalleProductoSelectDto>> AgregarAsync(int ordenId, DetalleProductoCreateDto dto)
    {
        var validation = ServiceValidation.ValidateId<DetalleProductoSelectDto>(ordenId, "orden") ??
            ServiceValidation.ValidateDto<DetalleProductoSelectDto>(dto);
        if (validation is not null)
        {
            return Task.FromResult(validation);
        }

        validation = ValidateDetalle(dto.ProductoId, dto.Cantidad, dto.PrecioUnitarioFOB, dto.MargenDeseado);
        return validation is not null ? Task.FromResult(validation) : _repository.AgregarAsync(ordenId, dto);
    }

    // Valida cantidad, precio FOB y margen antes de actualizar el detalle.
    public Task<ServiceResult<DetalleProductoSelectDto>> ActualizarAsync(DetalleProductoEditDto dto)
    {
        if (dto is null)
        {
            return Task.FromResult(ServiceResult<DetalleProductoSelectDto>.Fail("Los datos recibidos son requeridos."));
        }

        var validation = ServiceValidation.ValidateId<DetalleProductoSelectDto>(dto.Id, "detalle de producto") ??
            ServiceValidation.ValidateDto<DetalleProductoSelectDto>(dto);
        if (validation is not null)
        {
            return Task.FromResult(validation);
        }

        validation = ValidateDetalle(null, dto.Cantidad, dto.PrecioUnitarioFOB, dto.MargenDeseado);
        return validation is not null ? Task.FromResult(validation) : _repository.ActualizarAsync(dto);
    }

    // Valida que el detalle solicitado sea valido antes de eliminarlo.
    public Task<ServiceResult> EliminarAsync(int id)
    {
        var validation = ServiceValidation.ValidateId(id, "detalle de producto");
        return validation is not null ? Task.FromResult(validation) : _repository.EliminarAsync(id);
    }

    // Valida que la orden solicitada sea valida antes de consultar sus productos.
    public Task<ServiceResult<IEnumerable<DetalleProductoSelectDto>>> ObtenerPorOrdenAsync(int ordenId)
    {
        var validation = ServiceValidation.ValidateId<IEnumerable<DetalleProductoSelectDto>>(ordenId, "orden");
        return validation is not null ? Task.FromResult(validation) : _repository.ObtenerPorOrdenAsync(ordenId);
    }

    // Valida producto, cantidad, precio FOB y margen deseado segun las reglas de negocio.
    private static ServiceResult<DetalleProductoSelectDto>? ValidateDetalle(int? productoId, decimal cantidad, decimal precioUnitarioFob, decimal margenDeseado)
    {
        var validation = productoId.HasValue
            ? ServiceValidation.ValidateId<DetalleProductoSelectDto>(productoId.Value, "producto")
            : null;

        return validation ??
            ServiceValidation.ValidatePositive<DetalleProductoSelectDto>(cantidad, "La cantidad") ??
            ServiceValidation.ValidatePositive<DetalleProductoSelectDto>(precioUnitarioFob, "El precio unitario FOB") ??
            ServiceValidation.ValidateMargin<DetalleProductoSelectDto>(margenDeseado, "El margen deseado");
    }
}
