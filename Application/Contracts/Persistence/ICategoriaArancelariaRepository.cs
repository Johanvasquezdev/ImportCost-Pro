using Application.Common;
using Application.DTOs.CategoriasArancelarias;

namespace Application.Contracts.Persistence;

// Define las operaciones de persistencia requeridas para gestionar CategoriaArancelaria desde la capa web.
public interface ICategoriaArancelariaRepository
{
    Task<ServiceResult<CategoriaArancelariaSelectDto>> CrearAsync(CategoriaArancelariaCreateDto dto);
    Task<ServiceResult<CategoriaArancelariaSelectDto>> ActualizarAsync(CategoriaArancelariaEditDto dto);
    Task<ServiceResult> EliminarAsync(int id);
    Task<ServiceResult<CategoriaArancelariaSelectDto>> ObtenerPorIdAsync(int id);
    Task<ServiceResult<IEnumerable<CategoriaArancelariaSelectDto>>> ObtenerActivasAsync();
    Task<ServiceResult<IEnumerable<CategoriaArancelariaSelectDto>>> ObtenerTodasAsync();
}
