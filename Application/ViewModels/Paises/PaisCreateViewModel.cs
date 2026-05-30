using System.ComponentModel.DataAnnotations;
using Application.DTOs.Paises;
using Application.Validators;

namespace Application.ViewModels.Paises;

/// <summary>
/// ViewModel para crear un nuevo país.
/// Contiene el DTO de crear país.
/// </summary>
public class PaisCreateViewModel : IValidatableObject
{
    [Required(ErrorMessage = "Los datos del pais son requeridos.")]
    public PaisCreateDto PaisDto { get; set; } = new();
    /// <summary>
    /// Ejecuta validaciones MVC server-side sobre los datos capturados por el formulario.
    /// </summary>
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext) =>
        ViewModelValidation.Validate(PaisDto, nameof(PaisDto));
}
