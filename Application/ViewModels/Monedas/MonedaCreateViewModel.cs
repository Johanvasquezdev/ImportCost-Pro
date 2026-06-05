using System.ComponentModel.DataAnnotations;
using Application.DTOs.Monedas;
using Application.Validators;

namespace Application.ViewModels.Monedas;

public class MonedaCreateViewModel : IValidatableObject
{
    [Required(ErrorMessage = "Los datos de la moneda son requeridos.")]
    public MonedaCreateDto MonedaDto { get; set; } = new();
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext) =>
        ViewModelValidation.Validate(MonedaDto, nameof(MonedaDto));
}
