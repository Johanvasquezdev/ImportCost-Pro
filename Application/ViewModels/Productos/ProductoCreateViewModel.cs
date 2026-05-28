using Application.DTOs.CategoriasArancelarias;
using Application.DTOs.Productos;

namespace Application.ViewModels.Productos;

/// <summary>
/// ViewModel para crear un nuevo producto.
/// Contiene el DTO de crear producto + lista de categorías arancelarias.
/// </summary>
public class ProductoCreateViewModel
{
    public ProductoCreateDto ProductoDto { get; set; } = new();
    public IEnumerable<CategoriaArancelariaSelectDto> CategoriasArancelarias { get; set; } = [];
}
