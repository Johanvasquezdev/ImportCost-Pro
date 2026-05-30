using System.ComponentModel.DataAnnotations;
using Application.DTOs.DetalleProductos;
using Application.Validators;

namespace Application.ViewModels.DetallesProducto;

/// <summary>
/// ViewModel para editar un detalle de producto en una orden.
/// Contiene el DTO de editar detalle + contexto de la orden.
/// </summary>
public class DetalleProductoEditViewModel : IValidatableObject
{
    [Required(ErrorMessage = "Los datos del detalle de producto son requeridos.")]
    public DetalleProductoEditDto DetalleDto { get; set; } = new();
    public int OrdenId { get; set; }
    public string ProductoNombre { get; set; } = string.Empty;
    /// <summary>
    /// Ejecuta validaciones MVC server-side sobre los datos capturados por el formulario.
    /// </summary>
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext) =>
        ViewModelValidation.Validate(DetalleDto, nameof(DetalleDto));
}
