using Application.Common;
using Application.DTOs.ConfiguracionImpuestos;

namespace Application.Contracts.Persistence;

// Define las operaciones de persistencia requeridas para gestionar ConfiguracionImpuestos desde la capa web.
public interface IConfiguracionImpuestosRepository
{
    Task<ServiceResult<ConfiguracionImpuestosSelectDto>> ObtenerAsync();
    Task<ServiceResult<ConfiguracionImpuestosSelectDto>> GuardarAsync(ConfiguracionImpuestosCreateDto dto);
}
