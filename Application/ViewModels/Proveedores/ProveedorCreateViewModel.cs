using System.ComponentModel.DataAnnotations;
using Application.DTOs.Monedas;
using Application.Validators;
using Application.DTOs.Paises;
using Application.DTOs.Proveedores;

namespace Application.ViewModels.Proveedores;

public class ProveedorCreateViewModel : IValidatableObject
{
    [Required(ErrorMessage = "Los datos del proveedor son requeridos.")]
    public ProveedorCreateDto ProveedorDto { get; set; } = new();
    public IEnumerable<PaisSelectDto> Paises { get; set; } = [];
    public IEnumerable<MonedaSelectDto> Monedas { get; set; } = [];
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext) =>
        ViewModelValidation.Validate(ProveedorDto, nameof(ProveedorDto));
}
