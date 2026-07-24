using System.ComponentModel.DataAnnotations;
using Application.DTOs.GastosImportacion;
using Application.Validators;
using Application.DTOs.Monedas;

namespace Application.ViewModels.GastosImportacion;

public class GastoImportacionCreateViewModel : IValidatableObject
{
    [Required(ErrorMessage = "Los datos del gasto de importacion son requeridos.")]
    public GastoImportacionCreateDto GastoDto { get; set; } = new();
    public IEnumerable<MonedaSelectDto> Monedas { get; set; } = [];
    public int OrdenId { get; set; }
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext) =>
        ViewModelValidation.Validate(GastoDto, nameof(GastoDto));
}
