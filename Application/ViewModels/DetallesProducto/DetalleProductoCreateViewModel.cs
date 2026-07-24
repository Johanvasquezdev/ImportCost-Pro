using System.ComponentModel.DataAnnotations;
using Application.DTOs.DetalleProductos;
using Application.Validators;
using Application.DTOs.Productos;

namespace Application.ViewModels.DetallesProducto;

public class DetalleProductoCreateViewModel : IValidatableObject
{
    [Required(ErrorMessage = "Los datos del detalle de producto son requeridos.")]
    public DetalleProductoCreateDto DetalleDto { get; set; } = new();
    public IEnumerable<ProductoSelectDto> Productos { get; set; } = [];
    public int OrdenId { get; set; }
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext) =>
        ViewModelValidation.Validate(DetalleDto, nameof(DetalleDto));
}
