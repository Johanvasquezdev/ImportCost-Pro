using System.ComponentModel.DataAnnotations;
using Application.DTOs.GastosImportacion;
using Application.Validators;
using Application.DTOs.Monedas;

namespace Application.ViewModels.GastosImportacion;

/// <summary>
/// ViewModel para registrar un gasto de importación en una orden.
/// Contiene el DTO de crear gasto + lista de monedas disponibles.
/// </summary>
public class GastoImportacionCreateViewModel : IValidatableObject
{
    [Required(ErrorMessage = "Los datos del gasto de importacion son requeridos.")]
    public GastoImportacionCreateDto GastoDto { get; set; } = new();
    public IEnumerable<MonedaSelectDto> Monedas { get; set; } = [];
    public int OrdenId { get; set; }
    /// <summary>
    /// Ejecuta validaciones MVC server-side sobre los datos capturados por el formulario.
    /// </summary>
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext) =>
        ViewModelValidation.Validate(GastoDto, nameof(GastoDto));
}
