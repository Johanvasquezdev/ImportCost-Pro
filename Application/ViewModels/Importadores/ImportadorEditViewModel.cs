using System.ComponentModel.DataAnnotations;
using Application.DTOs.Importadores;
using Application.Validators;
using Application.DTOs.Paises;

namespace Application.ViewModels.Importadores;

public class ImportadorEditViewModel : IValidatableObject
{
    [Required(ErrorMessage = "Los datos del importador son requeridos.")]
    public ImportadorEditDto ImportadorDto { get; set; } = new();
    public IEnumerable<PaisSelectDto> Paises { get; set; } = [];
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext) =>
        ViewModelValidation.Validate(ImportadorDto, nameof(ImportadorDto));
}
