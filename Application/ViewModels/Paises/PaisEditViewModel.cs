using System.ComponentModel.DataAnnotations;
using Application.DTOs.Paises;
using Application.Validators;

namespace Application.ViewModels.Paises;

public class PaisEditViewModel : IValidatableObject
{
    [Required(ErrorMessage = "Los datos del pais son requeridos.")]
    public PaisEditDto PaisDto { get; set; } = new();
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext) =>
        ViewModelValidation.Validate(PaisDto, nameof(PaisDto));
}
