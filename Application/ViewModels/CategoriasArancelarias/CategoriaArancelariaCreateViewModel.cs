using Application.DTOs.CategoriasArancelarias;

namespace Application.ViewModels.CategoriasArancelarias;

/// <summary>
/// ViewModel para crear una nueva categoría arancelaria.
/// Contiene el DTO de crear categoría arancelaria.
/// </summary>
public class CategoriaArancelariaCreateViewModel
{
    public CategoriaArancelariaCreateDto CategoriaDto { get; set; } = new();
}
