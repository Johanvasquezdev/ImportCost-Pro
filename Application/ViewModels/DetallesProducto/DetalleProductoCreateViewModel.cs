using System.ComponentModel.DataAnnotations;
using Application.DTOs.DetalleProductos;
using Application.Validators;
using Application.DTOs.Productos;

namespace Application.ViewModels.DetallesProducto;

/// <summary>
/// ViewModel para agregar un producto a una orden.
/// Contiene el DTO de crear detalle + lista de productos disponibles.
/// </summary>
public class DetalleProductoCreateViewModel : IValidatableObject
{
    [Required(ErrorMessage = "Los datos del detalle de producto son requeridos.")]
    public DetalleProductoCreateDto DetalleDto { get; set; } = new();
    public IEnumerable<ProductoSelectDto> Productos { get; set; } = [];
    public int OrdenId { get; set; }
    /// <summary>
    /// Ejecuta validaciones MVC server-side sobre los datos capturados por el formulario.
    /// </summary>
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext) =>
        ViewModelValidation.Validate(DetalleDto, nameof(DetalleDto));
}
