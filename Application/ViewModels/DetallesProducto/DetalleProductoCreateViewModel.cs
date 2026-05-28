using Application.DTOs.DetalleProductos;
using Application.DTOs.Productos;

namespace Application.ViewModels.DetallesProducto;

/// <summary>
/// ViewModel para agregar un producto a una orden.
/// Contiene el DTO de crear detalle + lista de productos disponibles.
/// </summary>
public class DetalleProductoCreateViewModel
{
    public DetalleProductoCreateDto DetalleDto { get; set; } = new();
    public IEnumerable<ProductoSelectDto> Productos { get; set; } = [];
    public int OrdenId { get; set; }
}
