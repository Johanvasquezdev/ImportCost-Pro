using System.ComponentModel.DataAnnotations;
using Application.DTOs.Monedas;
using Application.Validators;

namespace Application.ViewModels.Monedas;

/// <summary>
/// ViewModel para crear una nueva moneda.
/// Contiene el DTO de crear moneda.
/// </summary>
public class MonedaCreateViewModel : IValidatableObject
{
    [Required(ErrorMessage = "Los datos de la moneda son requeridos.")]
    public MonedaCreateDto MonedaDto { get; set; } = new();
    /// <summary>
    /// Ejecuta validaciones MVC server-side sobre los datos capturados por el formulario.
    /// </summary>
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext) =>
        ViewModelValidation.Validate(MonedaDto, nameof(MonedaDto));
}
