using Application.Common;
using Application.DTOs.CategoriasArancelarias;

namespace Application.contracts;

// Define el contrato ICategoriaArancelariaService para exponer operaciones de esta capa.
public interface ICategoriaArancelariaService
{
    Task<ServiceResult<CategoriaArancelariaSelectDto>> CrearAsync(CategoriaArancelariaCreateDto dto);
    Task<ServiceResult<CategoriaArancelariaSelectDto>> ActualizarAsync(CategoriaArancelariaEditDto dto);
    Task<ServiceResult> EliminarAsync(int id);
    Task<ServiceResult<CategoriaArancelariaSelectDto>> ObtenerPorIdAsync(int id);
    Task<ServiceResult<IEnumerable<CategoriaArancelariaSelectDto>>> ObtenerActivasAsync();
    Task<ServiceResult<IEnumerable<CategoriaArancelariaSelectDto>>> ObtenerTodasAsync();
}
