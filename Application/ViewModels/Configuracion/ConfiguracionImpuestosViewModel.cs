using System.ComponentModel.DataAnnotations;
using Application.DTOs.ConfiguracionImpuestos;
using Application.Validators;

namespace Application.ViewModels.Configuracion;

public class ConfiguracionImpuestosViewModel : IValidatableObject
{
    public ConfiguracionImpuestosSelectDto ConfiguracionActual { get; set; } = new();
    [Required(ErrorMessage = "Los datos de configuracion de impuestos son requeridos.")]
    public ConfiguracionImpuestosCreateDto ConfiguracionDto { get; set; } = new();
    public string UltimaActualizacion { get; set; } = string.Empty;
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext) =>
        ViewModelValidation.Validate(ConfiguracionDto, nameof(ConfiguracionDto));
}
