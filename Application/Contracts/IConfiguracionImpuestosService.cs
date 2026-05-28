using Application.Common;
using Application.DTOs.ConfiguracionImpuestos;

namespace Application.contracts;

// Define las operaciones de aplicacion para gestionar ConfiguracionImpuestos desde la capa web.
public interface IConfiguracionImpuestosService
{
    Task<ServiceResult<ConfiguracionImpuestosSelectDto>> ObtenerAsync();
    Task<ServiceResult<ConfiguracionImpuestosSelectDto>> GuardarAsync(ConfiguracionImpuestosCreateDto dto);
}
