using System.ComponentModel.DataAnnotations;
using Application.DTOs.Paises;
using Application.Validators;

namespace Application.ViewModels.Paises;

public class PaisCreateViewModel : IValidatableObject
{
    [Required(ErrorMessage = "Los datos del pais son requeridos.")]
    public PaisCreateDto PaisDto { get; set; } = new();
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext) =>
        ViewModelValidation.Validate(PaisDto, nameof(PaisDto));
}
