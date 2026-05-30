using System.ComponentModel.DataAnnotations;
using Application.DTOs.Importadores;
using Application.Validators;
using Application.DTOs.Paises;

namespace Application.ViewModels.Importadores;

/// <summary>
/// ViewModel para crear un nuevo importador.
/// Contiene el DTO de crear importador + lista de países.
/// </summary>
public class ImportadorCreateViewModel : IValidatableObject
{
    [Required(ErrorMessage = "Los datos del importador son requeridos.")]
    public ImportadorCreateDto ImportadorDto { get; set; } = new();
    public IEnumerable<PaisSelectDto> Paises { get; set; } = [];
    /// <summary>
    /// Ejecuta validaciones MVC server-side sobre los datos capturados por el formulario.
    /// </summary>
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext) =>
        ViewModelValidation.Validate(ImportadorDto, nameof(ImportadorDto));
}
