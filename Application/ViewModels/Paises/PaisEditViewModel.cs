using System.ComponentModel.DataAnnotations;
using Application.DTOs.Paises;
using Application.Validators;

namespace Application.ViewModels.Paises;

/// <summary>
/// ViewModel para editar un país existente.
/// Contiene el DTO de editar país.
/// </summary>
public class PaisEditViewModel : IValidatableObject
{
    [Required(ErrorMessage = "Los datos del pais son requeridos.")]
    public PaisEditDto PaisDto { get; set; } = new();
    /// <summary>
    /// Ejecuta validaciones MVC server-side sobre los datos capturados por el formulario.
    /// </summary>
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext) =>
        ViewModelValidation.Validate(PaisDto, nameof(PaisDto));
}
