using Application.Contracts;
using Application.DTOs.DetalleProductos;
using Persistence.Common;
using Persistence.Entities;
using Persistence.Repositories.Interfaces;

namespace Application.Services;

// Coordina las reglas de negocio de productos dentro de ordenes y delega la persistencia al repositorio.
public class DetalleProductoService : IDetalleProductoService
{
    private readonly IDetalleProductoRepository _repository;
    private readonly IOrdenImportacionRepository _ordenRepository;
    private readonly IProductoRepository _productoRepository;

    public DetalleProductoService(IDetalleProductoRepository repository, IOrdenImportacionRepository ordenRepository, IProductoRepository productoRepository)
    {
        _repository = repository;
        _ordenRepository = ordenRepository;
        _productoRepository = productoRepository;
    }

    public async Task<ServiceResult<DetalleProductoSelectDto>> AgregarAsync(int ordenId, DetalleProductoCreateDto dto)
    {
        var validation = ServiceValidation.ValidateId<DetalleProductoSelectDto>(ordenId, "orden") ??
            ServiceValidation.ValidateDto<DetalleProductoSelectDto>(dto) ??
            ValidateDetalle(dto?.ProductoId, dto?.Cantidad ?? 0, dto?.PrecioUnitarioFOB ?? 0, dto?.MargenDeseado ?? 0);
        if (validation is not null)
        {
            return validation;
        }

        var orden = await _ordenRepository.GetByIdAsync(ordenId);
        if (orden is null)
        {
            return ServiceResult<DetalleProductoSelectDto>.Fail("Orden no encontrada.");
        }

        if (orden.Estado != EstadoOrden.Abierta)
        {
            return ServiceResult<DetalleProductoSelectDto>.Fail("No se pueden agregar productos a una orden que no esta en estado Abierta.");
        }

        var producto = await _productoRepository.GetByIdAsync(dto!.ProductoId);
        if (producto is null || !producto.Activo)
        {
            return ServiceResult<DetalleProductoSelectDto>.Fail("El producto seleccionado no existe o no esta activo.");
        }

        if (await _repository.ExistsProductInOrderAsync(ordenId, dto.ProductoId))
        {
            return ServiceResult<DetalleProductoSelectDto>.Fail("Este producto ya fue agregado a la orden.");
        }

        var detalle = new DetalleProducto
        {
            OrdenImportacionId = ordenId,
            ProductoId = dto.ProductoId,
            Cantidad = dto.Cantidad,
            PrecioUnitarioFOB = dto.PrecioUnitarioFOB,
            MargenDeseado = dto.MargenDeseado,
            FOBSubtotal = dto.Cantidad * dto.PrecioUnitarioFOB
        };

        await _repository.AddAsync(detalle);
        await _repository.SaveChangesAsync();
        await RecalcularFobTotalOrdenAsync(ordenId);

        detalle = await _repository.GetByIdAsync(detalle.Id) ?? detalle;
        return ServiceResult<DetalleProductoSelectDto>.Ok(MapToDto(detalle));
    }

    public async Task<ServiceResult<DetalleProductoSelectDto>> ActualizarAsync(DetalleProductoEditDto dto)
    {
        var validation = ServiceValidation.ValidateDto<DetalleProductoSelectDto>(dto) ??
            ServiceValidation.ValidateId<DetalleProductoSelectDto>(dto?.Id ?? 0, "detalle de producto") ??
            ValidateDetalle(null, dto?.Cantidad ?? 0, dto?.PrecioUnitarioFOB ?? 0, dto?.MargenDeseado ?? 0);
        if (validation is not null)
        {
            return validation;
        }

        var detalle = await _repository.GetByIdAsync(dto!.Id);
        if (detalle is null)
        {
            return ServiceResult<DetalleProductoSelectDto>.Fail("Detalle no encontrado.");
        }

        if (detalle.OrdenImportacion?.Estado != EstadoOrden.Abierta)
        {
            return ServiceResult<DetalleProductoSelectDto>.Fail("No se pueden editar productos de una orden que no esta en estado Abierta.");
        }

        detalle.Cantidad = dto.Cantidad;
        detalle.PrecioUnitarioFOB = dto.PrecioUnitarioFOB;
        detalle.MargenDeseado = dto.MargenDeseado;
        detalle.FOBSubtotal = dto.Cantidad * dto.PrecioUnitarioFOB;

        _repository.Update(detalle);
        await _repository.SaveChangesAsync();
        await RecalcularFobTotalOrdenAsync(detalle.OrdenImportacionId);

        detalle = await _repository.GetByIdAsync(detalle.Id) ?? detalle;
        return ServiceResult<DetalleProductoSelectDto>.Ok(MapToDto(detalle));
    }

    public async Task<ServiceResult> EliminarAsync(int id)
    {
        var validation = ServiceValidation.ValidateId(id, "detalle de producto");
        if (validation is not null)
        {
            return validation;
        }

        var detalle = await _repository.GetByIdAsync(id);
        if (detalle is null)
        {
            return ServiceResult.Fail("Detalle no encontrado.");
        }

        if (detalle.OrdenImportacion?.Estado != EstadoOrden.Abierta)
        {
            return ServiceResult.Fail("No se puede eliminar este producto porque la orden ya fue calculada, cerrada o cancelada.");
        }

        var ordenId = detalle.OrdenImportacionId;
        _repository.Remove(detalle);
        await _repository.SaveChangesAsync();
        await RecalcularFobTotalOrdenAsync(ordenId);

        return ServiceResult.Ok();
    }

    public async Task<ServiceResult<IEnumerable<DetalleProductoSelectDto>>> ObtenerPorOrdenAsync(int ordenId)
    {
        var validation = ServiceValidation.ValidateId<IEnumerable<DetalleProductoSelectDto>>(ordenId, "orden");
        if (validation is not null)
        {
            return validation;
        }

        return ServiceResult<IEnumerable<DetalleProductoSelectDto>>.Ok((await _repository.GetByOrderAsync(ordenId)).Select(MapToDto));
    }

    public async Task<ServiceResult<DetalleProductoSelectDto>> ObtenerPorIdAsync(int id)
    {
        var validation = ServiceValidation.ValidateId<DetalleProductoSelectDto>(id, "detalle de producto");
        if (validation is not null)
        {
            return validation;
        }

        var detalle = await _repository.GetByIdAsync(id);
        return detalle is null
            ? ServiceResult<DetalleProductoSelectDto>.Fail("Detalle no encontrado.")
            : ServiceResult<DetalleProductoSelectDto>.Ok(MapToDto(detalle));
    }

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

    // Recalcula el FOB total de la orden a partir de sus productos y mantiene la regla en Application.
    private async Task RecalcularFobTotalOrdenAsync(int ordenId)
    {
        var orden = await _ordenRepository.GetByIdAsync(ordenId);
        if (orden is null)
        {
            return;
        }

        var detalles = await _repository.GetByOrderAsync(ordenId);
        orden.FOBTotal = detalles.Sum(detalle => detalle.FOBSubtotal);

        _ordenRepository.Update(orden);
        await _ordenRepository.SaveChangesAsync();
    }

    private static DetalleProductoSelectDto MapToDto(DetalleProducto detalle) => new()
    {
        Id = detalle.Id,
        OrdenImportacionId = detalle.OrdenImportacionId,
        ProductoId = detalle.ProductoId,
        ProductoNombre = detalle.Producto?.Nombre ?? string.Empty,
        Cantidad = detalle.Cantidad,
        PrecioUnitarioFOB = detalle.PrecioUnitarioFOB,
        MargenDeseado = detalle.MargenDeseado,
        FOBSubtotal = detalle.FOBSubtotal
    };
}
