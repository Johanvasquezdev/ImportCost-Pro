using Application.DTOs.OrdenesImportacion;
using Application.Interfaces;
using Application.Contracts;

namespace Application.Services;

// Coordina las validaciones de aplicacion para OrdenImportacion antes de delegar la persistencia.
public class OrdenImportacionService : IOrdenImportacionService
{
    private readonly IOrdenImportacionRepository _repository;

    public OrdenImportacionService(IOrdenImportacionRepository repository)
    {
        _repository = repository;
    }

    // Valida cabecera, importador, proveedor, pais, moneda y fecha antes de crear la orden.
    public Task<ServiceResult<OrdenImportacionSelectDto>> CrearAsync(OrdenImportacionCreateDto dto)
    {
        var validation = ServiceValidation.ValidateDto<OrdenImportacionSelectDto>(dto);
        if (validation is not null)
        {
            return Task.FromResult(validation);
        }

        validation = ValidateOrden(dto.NumeroOrden, dto.ImportadorId, dto.ProveedorId, dto.PaisOrigenId, dto.MonedaId, dto.FechaOrden, dto.Observaciones);
        return validation is not null ? Task.FromResult(validation) : _repository.CrearAsync(dto);
    }

    // Valida el identificador y cabecera de la orden antes de actualizarla.
    public Task<ServiceResult<OrdenImportacionSelectDto>> ActualizarAsync(OrdenImportacionEditDto dto)
    {
        if (dto is null)
        {
            return Task.FromResult(ServiceResult<OrdenImportacionSelectDto>.Fail("Los datos recibidos son requeridos."));
        }

        var validation = ServiceValidation.ValidateId<OrdenImportacionSelectDto>(dto.Id, "orden") ??
            ServiceValidation.ValidateDto<OrdenImportacionSelectDto>(dto);
        if (validation is not null)
        {
            return Task.FromResult(validation);
        }

        validation = ValidateOrden(dto.NumeroOrden, dto.ImportadorId, dto.ProveedorId, dto.PaisOrigenId, dto.MonedaId, dto.FechaOrden, dto.Observaciones);
        return validation is not null ? Task.FromResult(validation) : _repository.ActualizarAsync(dto);
    }

    // Valida que la orden solicitada sea valida antes de eliminarla.
    public Task<ServiceResult> EliminarAsync(int id)
    {
        var validation = ServiceValidation.ValidateId(id, "orden");
        return validation is not null ? Task.FromResult(validation) : _repository.EliminarAsync(id);
    }

    // Valida que la orden solicitada sea valida antes de consultarla.
    public Task<ServiceResult<OrdenImportacionSelectDto>> ObtenerPorIdAsync(int id)
    {
        var validation = ServiceValidation.ValidateId<OrdenImportacionSelectDto>(id, "orden");
        return validation is not null ? Task.FromResult(validation) : _repository.ObtenerPorIdAsync(id);
    }

    public Task<ServiceResult<IEnumerable<OrdenImportacionSelectDto>>> ObtenerTodas() => _repository.ObtenerTodas();

    // Valida que la orden solicitada sea valida antes de cancelarla.
    public Task<ServiceResult> CancelarAsync(int id)
    {
        var validation = ServiceValidation.ValidateId(id, "orden");
        return validation is not null ? Task.FromResult(validation) : _repository.CancelarAsync(id);
    }

    // Valida que la orden solicitada sea valida antes de cerrarla.
    public Task<ServiceResult> CerrarAsync(int id)
    {
        var validation = ServiceValidation.ValidateId(id, "orden");
        return validation is not null ? Task.FromResult(validation) : _repository.CerrarAsync(id);
    }

    // Valida cabecera, relaciones principales y fecha de la orden.
    private static ServiceResult<OrdenImportacionSelectDto>? ValidateOrden(string numeroOrden, int importadorId, int proveedorId, int paisOrigenId, int monedaId, DateTime fechaOrden, string? observaciones)
    {
        return ServiceValidation.ValidateRequiredString<OrdenImportacionSelectDto>(numeroOrden, "El numero de orden") ??
            ServiceValidation.ValidateMaxLength<OrdenImportacionSelectDto>(numeroOrden, 50, "El numero de orden") ??
            ServiceValidation.ValidateId<OrdenImportacionSelectDto>(importadorId, "importador") ??
            ServiceValidation.ValidateId<OrdenImportacionSelectDto>(proveedorId, "proveedor") ??
            ServiceValidation.ValidateId<OrdenImportacionSelectDto>(paisOrigenId, "pais de origen") ??
            ServiceValidation.ValidateId<OrdenImportacionSelectDto>(monedaId, "moneda") ??
            ServiceValidation.ValidateDate<OrdenImportacionSelectDto>(fechaOrden, "La fecha de orden") ??
            ServiceValidation.ValidateMaxLength<OrdenImportacionSelectDto>(observaciones, 500, "Las observaciones");
    }
}
