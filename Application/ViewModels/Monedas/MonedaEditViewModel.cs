using System.ComponentModel.DataAnnotations;
using Application.DTOs.Monedas;
using Application.Validators;

namespace Application.ViewModels.Monedas;

/// <summary>
/// ViewModel para editar una moneda existente.
/// Contiene el DTO de editar moneda.
/// </summary>
public class MonedaEditViewModel : IValidatableObject
{
    [Required(ErrorMessage = "Los datos de la moneda son requeridos.")]
    public MonedaEditDto MonedaDto { get; set; } = new();
    /// <summary>
    /// Ejecuta validaciones MVC server-side sobre los datos capturados por el formulario.
    /// </summary>
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext) =>
        ViewModelValidation.Validate(MonedaDto, nameof(MonedaDto));
}
