using System.ComponentModel.DataAnnotations;
using Application.DTOs.Importadores;
using Application.Validators;
using Application.DTOs.Paises;

namespace Application.ViewModels.Importadores;

/// <summary>
/// ViewModel para editar un importador existente.
/// Contiene el DTO de editar importador + lista de países.
/// </summary>
public class ImportadorEditViewModel : IValidatableObject
{
    [Required(ErrorMessage = "Los datos del importador son requeridos.")]
    public ImportadorEditDto ImportadorDto { get; set; } = new();
    public IEnumerable<PaisSelectDto> Paises { get; set; } = [];
    /// <summary>
    /// Ejecuta validaciones MVC server-side sobre los datos capturados por el formulario.
    /// </summary>
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext) =>
        ViewModelValidation.Validate(ImportadorDto, nameof(ImportadorDto));
}
