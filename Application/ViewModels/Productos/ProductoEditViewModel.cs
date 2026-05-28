using Application.DTOs.CategoriasArancelarias;
using Application.DTOs.Productos;

namespace Application.ViewModels.Productos;

/// <summary>
/// ViewModel para editar un producto existente.
/// Contiene el DTO de editar producto + lista de categorías.
/// Flag indica si puede cambiar la categoría (depende de si el producto está en órdenes).
/// </summary>
public class ProductoEditViewModel
{
    public ProductoEditDto ProductoDto { get; set; } = new();
    public IEnumerable<CategoriaArancelariaSelectDto> CategoriasArancelarias { get; set; } = [];
    public bool PuedeCambiarCategoria { get; set; }
}
