using System.ComponentModel.DataAnnotations;
using Application.DTOs.CategoriasArancelarias;
using Application.Validators;
using Application.DTOs.Productos;

namespace Application.ViewModels.Productos;

/// <summary>
/// ViewModel para editar un producto existente.
/// Contiene el DTO de editar producto + lista de categorías.
/// Flag indica si puede cambiar la categoría (depende de si el producto está en órdenes).
/// </summary>
public class ProductoEditViewModel : IValidatableObject
{
    [Required(ErrorMessage = "Los datos del producto son requeridos.")]
    public ProductoEditDto ProductoDto { get; set; } = new();
    public IEnumerable<CategoriaArancelariaSelectDto> CategoriasArancelarias { get; set; } = [];
    public bool PuedeCambiarCategoria { get; set; }
    /// <summary>
    /// Ejecuta validaciones MVC server-side sobre los datos capturados por el formulario.
    /// </summary>
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext) =>
        ViewModelValidation.Validate(ProductoDto, nameof(ProductoDto));
}
