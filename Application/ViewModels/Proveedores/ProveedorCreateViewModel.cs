using System.ComponentModel.DataAnnotations;
using Application.DTOs.Monedas;
using Application.Validators;
using Application.DTOs.Paises;
using Application.DTOs.Proveedores;

namespace Application.ViewModels.Proveedores;

/// <summary>
/// ViewModel para crear un nuevo proveedor.
/// Contiene el DTO de crear proveedor + listas de países y monedas.
/// </summary>
public class ProveedorCreateViewModel : IValidatableObject
{
    [Required(ErrorMessage = "Los datos del proveedor son requeridos.")]
    public ProveedorCreateDto ProveedorDto { get; set; } = new();
    public IEnumerable<PaisSelectDto> Paises { get; set; } = [];
    public IEnumerable<MonedaSelectDto> Monedas { get; set; } = [];
    /// <summary>
    /// Ejecuta validaciones MVC server-side sobre los datos capturados por el formulario.
    /// </summary>
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext) =>
        ViewModelValidation.Validate(ProveedorDto, nameof(ProveedorDto));
}
