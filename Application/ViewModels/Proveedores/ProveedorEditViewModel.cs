using System.ComponentModel.DataAnnotations;
using Application.DTOs.Monedas;
using Application.Validators;
using Application.DTOs.Paises;
using Application.DTOs.Proveedores;

namespace Application.ViewModels.Proveedores;

/// <summary>
/// ViewModel para editar un proveedor existente.
/// Contiene el DTO de editar proveedor + listas de países y monedas.
/// Flags indican si puede cambiar país/moneda (depende de órdenes existentes).
/// </summary>
public class ProveedorEditViewModel : IValidatableObject
{
    [Required(ErrorMessage = "Los datos del proveedor son requeridos.")]
    public ProveedorEditDto ProveedorDto { get; set; } = new();
    public IEnumerable<PaisSelectDto> Paises { get; set; } = [];
    public IEnumerable<MonedaSelectDto> Monedas { get; set; } = [];
    public bool PuedeCambiarPais { get; set; }
    public bool PuedeCambiarMoneda { get; set; }
    /// <summary>
    /// Ejecuta validaciones MVC server-side sobre los datos capturados por el formulario.
    /// </summary>
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext) =>
        ViewModelValidation.Validate(ProveedorDto, nameof(ProveedorDto));
}
