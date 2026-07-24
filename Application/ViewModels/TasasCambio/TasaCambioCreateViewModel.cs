using System.ComponentModel.DataAnnotations;
using Application.DTOs.Monedas;
using Application.Validators;
using Application.DTOs.TasasCambio;

namespace Application.ViewModels.TasasCambio;

public class TasaCambioCreateViewModel : IValidatableObject
{
    [Required(ErrorMessage = "Los datos de la tasa de cambio son requeridos.")]
    public TasaCambioCreateDto TasaDto { get; set; } = new();
    public IEnumerable<MonedaSelectDto> Monedas { get; set; } = [];
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext) =>
        ViewModelValidation.Validate(TasaDto, nameof(TasaDto));
}
