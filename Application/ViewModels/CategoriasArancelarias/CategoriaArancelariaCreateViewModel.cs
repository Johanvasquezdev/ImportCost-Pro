using System.ComponentModel.DataAnnotations;
using Application.DTOs.CategoriasArancelarias;
using Application.Validators;

namespace Application.ViewModels.CategoriasArancelarias;

public class CategoriaArancelariaCreateViewModel : IValidatableObject
{
    [Required(ErrorMessage = "Los datos de la categoria arancelaria son requeridos.")]
    public CategoriaArancelariaCreateDto CategoriaDto { get; set; } = new();
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext) =>
        ViewModelValidation.Validate(CategoriaDto, nameof(CategoriaDto));
}
