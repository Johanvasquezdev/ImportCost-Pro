using System.ComponentModel.DataAnnotations;
using Application.DTOs.CategoriasArancelarias;
using Application.Validators;

namespace Application.ViewModels.CategoriasArancelarias;

/// <summary>
/// ViewModel para crear una nueva categoría arancelaria.
/// Contiene el DTO de crear categoría arancelaria.
/// </summary>
public class CategoriaArancelariaCreateViewModel : IValidatableObject
{
    [Required(ErrorMessage = "Los datos de la categoria arancelaria son requeridos.")]
    public CategoriaArancelariaCreateDto CategoriaDto { get; set; } = new();
    /// <summary>
    /// Ejecuta validaciones MVC server-side sobre los datos capturados por el formulario.
    /// </summary>
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext) =>
        ViewModelValidation.Validate(CategoriaDto, nameof(CategoriaDto));
}
