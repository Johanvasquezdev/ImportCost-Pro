using System.ComponentModel.DataAnnotations;
using Application.DTOs.Importadores;
using Application.Validators;
using Application.DTOs.Paises;

namespace Application.ViewModels.Importadores;

public class ImportadorCreateViewModel : IValidatableObject
{
    [Required(ErrorMessage = "Los datos del importador son requeridos.")]
    public ImportadorCreateDto ImportadorDto { get; set; } = new();
    public IEnumerable<PaisSelectDto> Paises { get; set; } = [];
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext) =>
        ViewModelValidation.Validate(ImportadorDto, nameof(ImportadorDto));
}
