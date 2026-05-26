using Application.Common;
using Application.DTOs.ConfiguracionImpuestos;

namespace Application.contracts;

public interface IConfiguracionImpuestosService
{
    Task<ServiceResult<ConfiguracionImpuestosSelectDto>> ObtenerAsync();
    Task<ServiceResult<ConfiguracionImpuestosSelectDto>> GuardarAsync(ConfiguracionImpuestosCreateDto dto);
}