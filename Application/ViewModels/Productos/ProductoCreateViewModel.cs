using System.ComponentModel.DataAnnotations;
using Application.DTOs.CategoriasArancelarias;
using Application.Validators;
using Application.DTOs.Productos;

namespace Application.ViewModels.Productos;

/// <summary>
/// ViewModel para crear un nuevo producto.
/// Contiene el DTO de crear producto + lista de categorías arancelarias.
/// </summary>
public class ProductoCreateViewModel : IValidatableObject
{
    [Required(ErrorMessage = "Los datos del producto son requeridos.")]
    public ProductoCreateDto ProductoDto { get; set; } = new();
    public IEnumerable<CategoriaArancelariaSelectDto> CategoriasArancelarias { get; set; } = [];
    /// <summary>
    /// Ejecuta validaciones MVC server-side sobre los datos capturados por el formulario.
    /// </summary>
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext) =>
        ViewModelValidation.Validate(ProductoDto, nameof(ProductoDto));
}
