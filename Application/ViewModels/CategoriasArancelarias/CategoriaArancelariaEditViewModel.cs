using System.ComponentModel.DataAnnotations;
using Application.DTOs.CategoriasArancelarias;
using Application.Validators;

namespace Application.ViewModels.CategoriasArancelarias;

public class CategoriaArancelariaEditViewModel : IValidatableObject
{
    [Required(ErrorMessage = "Los datos de la categoria arancelaria son requeridos.")]
    public CategoriaArancelariaEditDto CategoriaDto { get; set; } = new();
    public bool PuedeCambiarPorcentajes { get; set; }
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext) =>
        ViewModelValidation.Validate(CategoriaDto, nameof(CategoriaDto));
}
