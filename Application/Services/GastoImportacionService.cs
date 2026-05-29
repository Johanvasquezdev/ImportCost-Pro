using Application.DTOs.GastosImportacion;
using Application.Interfaces;
using Application.Contracts;

namespace Application.Services;

// Coordina las validaciones de aplicacion para GastoImportacion antes de delegar la persistencia.
public class GastoImportacionService : IGastoImportacionService
{
    private readonly IGastoImportacionRepository _repository;

    public GastoImportacionService(IGastoImportacionRepository repository)
    {
        _repository = repository;
    }

    // Valida la orden, monto, moneda, fecha y metodo antes de agregar el gasto.
    public Task<ServiceResult<GastoImportacionSelectDto>> AgregarAsync(int ordenId, GastoImportacionCreateDto dto)
    {
        var validation = ServiceValidation.ValidateId<GastoImportacionSelectDto>(ordenId, "orden") ??
            ServiceValidation.ValidateDto<GastoImportacionSelectDto>(dto);

        return validation is not null ? Task.FromResult(validation) : _repository.AgregarAsync(ordenId, dto);
    }

    // Valida monto, fecha y metodo de distribucion antes de actualizar el gasto.
    public Task<ServiceResult<GastoImportacionSelectDto>> ActualizarAsync(GastoImportacionEditDto dto)
    {
        if (dto is null)
        {
            return Task.FromResult(ServiceResult<GastoImportacionSelectDto>.Fail("Los datos recibidos son requeridos."));
        }

        var validation = ServiceValidation.ValidateId<GastoImportacionSelectDto>(dto.Id, "gasto de importacion") ??
            ServiceValidation.ValidateDto<GastoImportacionSelectDto>(dto);

        return validation is not null ? Task.FromResult(validation) : _repository.ActualizarAsync(dto);
    }

    // Valida que el gasto solicitado sea valido antes de eliminarlo.
    public Task<ServiceResult> EliminarAsync(int id)
    {
        var validation = ServiceValidation.ValidateId(id, "gasto de importacion");
        return validation is not null ? Task.FromResult(validation) : _repository.EliminarAsync(id);
    }

    // Valida que la orden solicitada sea valida antes de consultar sus gastos.
    public Task<ServiceResult<IEnumerable<GastoImportacionSelectDto>>> ObtenerPorOrdenAsync(int ordenId)
    {
        var validation = ServiceValidation.ValidateId<IEnumerable<GastoImportacionSelectDto>>(ordenId, "orden");
        return validation is not null ? Task.FromResult(validation) : _repository.ObtenerPorOrdenAsync(ordenId);
    }
}
