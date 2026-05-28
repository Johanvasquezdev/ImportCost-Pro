using Application.DTOs.CategoriasArancelarias;

namespace Application.ViewModels.CategoriasArancelarias;

/// <summary>
/// ViewModel para listar categorías arancelarias.
/// Contiene lista de categorías y estadísticas.
/// </summary>
public class CategoriaArancelariaListViewModel
{
    public IEnumerable<CategoriaArancelariaSelectDto> Categorias { get; set; } = [];
    public int TotalCategorias { get; set; }
    public int CategoriasActivas { get; set; }
}
