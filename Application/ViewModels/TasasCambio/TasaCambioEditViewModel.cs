using System.ComponentModel.DataAnnotations;
using Application.DTOs.Monedas;
using Application.ViewModels;
using Application.DTOs.TasasCambio;

namespace Application.ViewModels.TasasCambio;

/// <summary>
/// ViewModel para editar una tasa de cambio existente.
/// Contiene el DTO de editar tasa + lista de monedas.
/// </summary>
public class TasaCambioEditViewModel : IValidatableObject
{
    public TasaCambioEditDto TasaDto { get; set; } = new();
    public IEnumerable<MonedaSelectDto> Monedas { get; set; } = [];
    /// <summary>
    /// Ejecuta validaciones MVC server-side sobre los datos capturados por el formulario.
    /// </summary>
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext) =>
        ViewModelValidation.Validate(TasaDto, nameof(TasaDto));
}
