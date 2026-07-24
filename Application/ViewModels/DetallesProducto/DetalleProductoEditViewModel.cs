using System.ComponentModel.DataAnnotations;
using Application.DTOs.DetalleProductos;
using Application.Validators;

namespace Application.ViewModels.DetallesProducto;

public class DetalleProductoEditViewModel : IValidatableObject
{
    [Required(ErrorMessage = "Los datos del detalle de producto son requeridos.")]
    public DetalleProductoEditDto DetalleDto { get; set; } = new();
    public int OrdenId { get; set; }
    public string ProductoNombre { get; set; } = string.Empty;
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext) =>
        ViewModelValidation.Validate(DetalleDto, nameof(DetalleDto));
}
