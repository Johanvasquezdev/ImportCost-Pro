using Application.DTOs.Paises;

namespace Application.ViewModels.Paises;

/// <summary>
/// ViewModel para editar un país existente.
/// Contiene el DTO de editar país.
/// </summary>
public class PaisEditViewModel
{
    public PaisEditDto PaisDto { get; set; } = new();
}
