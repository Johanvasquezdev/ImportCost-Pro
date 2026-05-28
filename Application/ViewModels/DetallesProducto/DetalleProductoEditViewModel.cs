using Application.DTOs.DetalleProductos;

namespace Application.ViewModels.DetallesProducto;

/// <summary>
/// ViewModel para editar un detalle de producto en una orden.
/// Contiene el DTO de editar detalle + contexto de la orden.
/// </summary>
public class DetalleProductoEditViewModel
{
    public DetalleProductoEditDto DetalleDto { get; set; } = new();
    public int OrdenId { get; set; }
    public string ProductoNombre { get; set; } = string.Empty;
}
