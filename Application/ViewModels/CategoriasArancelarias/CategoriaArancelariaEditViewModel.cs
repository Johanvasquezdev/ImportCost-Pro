using System.ComponentModel.DataAnnotations;
using Application.DTOs.CategoriasArancelarias;
using Application.Validators;

namespace Application.ViewModels.CategoriasArancelarias;

/// <summary>
/// ViewModel para editar una categoría arancelaria existente.
/// Contiene el DTO de editar categoría.
/// Flag indica si puede cambiar porcentajes (depende de si está en uso por productos).
/// </summary>
public class CategoriaArancelariaEditViewModel : IValidatableObject
{
    public CategoriaArancelariaEditDto CategoriaDto { get; set; } = new();
    public bool PuedeCambiarPorcentajes { get; set; }
    /// <summary>
    /// Ejecuta validaciones MVC server-side sobre los datos capturados por el formulario.
    /// </summary>
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext) =>
        ViewModelValidation.Validate(CategoriaDto, nameof(CategoriaDto));
}
