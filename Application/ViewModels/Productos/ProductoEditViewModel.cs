using System.ComponentModel.DataAnnotations;
using Application.DTOs.CategoriasArancelarias;
using Application.Validators;
using Application.DTOs.Productos;

namespace Application.ViewModels.Productos;

public class ProductoEditViewModel : IValidatableObject
{
    [Required(ErrorMessage = "Los datos del producto son requeridos.")]
    public ProductoEditDto ProductoDto { get; set; } = new();
    public IEnumerable<CategoriaArancelariaSelectDto> CategoriasArancelarias { get; set; } = [];
    public bool PuedeCambiarCategoria { get; set; }
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext) =>
        ViewModelValidation.Validate(ProductoDto, nameof(ProductoDto));
}
