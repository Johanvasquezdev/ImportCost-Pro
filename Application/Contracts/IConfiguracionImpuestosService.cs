using Application.Common;
using Application.DTOs.ConfiguracionImpuestos;

namespace Application.contracts;

// Define el contrato IConfiguracionImpuestosService para exponer operaciones de esta capa.
public interface IConfiguracionImpuestosService
{
    Task<ServiceResult<ConfiguracionImpuestosSelectDto>> ObtenerAsync();
    Task<ServiceResult<ConfiguracionImpuestosSelectDto>> GuardarAsync(ConfiguracionImpuestosCreateDto dto);
}
