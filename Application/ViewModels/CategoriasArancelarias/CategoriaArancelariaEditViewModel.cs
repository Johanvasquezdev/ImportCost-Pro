using Application.DTOs.CategoriasArancelarias;

namespace Application.ViewModels.CategoriasArancelarias;

/// <summary>
/// ViewModel para editar una categoría arancelaria existente.
/// Contiene el DTO de editar categoría.
/// Flag indica si puede cambiar porcentajes (depende de si está en uso por productos).
/// </summary>
public class CategoriaArancelariaEditViewModel
{
    public CategoriaArancelariaEditDto CategoriaDto { get; set; } = new();
    public bool PuedeCambiarPorcentajes { get; set; }
}
