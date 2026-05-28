using Application.DTOs.Paises;

namespace Application.ViewModels.Paises;

/// <summary>
/// ViewModel para crear un nuevo país.
/// Contiene el DTO de crear país.
/// </summary>
public class PaisCreateViewModel
{
    public PaisCreateDto PaisDto { get; set; } = new();
}
