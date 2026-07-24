using Application.DTOs.CategoriasArancelarias;

namespace Application.ViewModels.CategoriasArancelarias;

public class CategoriaArancelariaListViewModel
{
    public IEnumerable<CategoriaArancelariaSelectDto> Categorias { get; set; } = [];
    public int TotalCategorias { get; set; }
    public int CategoriasActivas { get; set; }
}
