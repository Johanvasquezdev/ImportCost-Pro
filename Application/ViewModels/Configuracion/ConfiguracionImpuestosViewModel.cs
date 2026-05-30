using System.ComponentModel.DataAnnotations;
using Application.DTOs.ConfiguracionImpuestos;
using Application.Validators;

namespace Application.ViewModels.Configuracion;

/// <summary>
/// ViewModel para editar la configuración de impuestos del sistema.
/// Solo existe un único registro de configuración.
/// Contiene el DTO de crear/actualizar configuración + información actual.
/// </summary>
public class ConfiguracionImpuestosViewModel : IValidatableObject
{
    public ConfiguracionImpuestosSelectDto ConfiguracionActual { get; set; } = new();
    [Required(ErrorMessage = "Los datos de configuracion de impuestos son requeridos.")]
    public ConfiguracionImpuestosCreateDto ConfiguracionDto { get; set; } = new();
    public string UltimaActualizacion { get; set; } = string.Empty;
    /// <summary>
    /// Ejecuta validaciones MVC server-side sobre los datos capturados por el formulario.
    /// </summary>
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext) =>
        ViewModelValidation.Validate(ConfiguracionDto, nameof(ConfiguracionDto));
}
