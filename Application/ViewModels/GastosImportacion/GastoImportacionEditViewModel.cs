using System.ComponentModel.DataAnnotations;
using Application.DTOs.GastosImportacion;
using Application.ViewModels;
using Application.DTOs.Monedas;

namespace Application.ViewModels.GastosImportacion;

/// <summary>
/// ViewModel para editar un gasto de importación.
/// Contiene el DTO de editar gasto + lista de monedas.
/// </summary>
public class GastoImportacionEditViewModel : IValidatableObject
{
    public GastoImportacionEditDto GastoDto { get; set; } = new();
    public IEnumerable<MonedaSelectDto> Monedas { get; set; } = [];
    public int OrdenId { get; set; }
    /// <summary>
    /// Ejecuta validaciones MVC server-side sobre los datos capturados por el formulario.
    /// </summary>
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext) =>
        ViewModelValidation.Validate(GastoDto, nameof(GastoDto));
}
