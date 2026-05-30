using System.ComponentModel.DataAnnotations;
using Application.DTOs.GastosImportacion;
using Application.Validators;
using Application.DTOs.Monedas;

namespace Application.ViewModels.GastosImportacion;

/// <summary>
/// ViewModel para editar un gasto de importación.
/// Contiene el DTO de editar gasto + lista de monedas.
/// </summary>
public class GastoImportacionEditViewModel : IValidatableObject
{
    [Required(ErrorMessage = "Los datos del gasto de importacion son requeridos.")]
    public GastoImportacionEditDto GastoDto { get; set; } = new();
    public IEnumerable<MonedaSelectDto> Monedas { get; set; } = [];
    public int OrdenId { get; set; }
    /// <summary>
    /// Ejecuta validaciones MVC server-side sobre los datos capturados por el formulario.
    /// </summary>
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext) =>
        ViewModelValidation.Validate(GastoDto, nameof(GastoDto));
}
