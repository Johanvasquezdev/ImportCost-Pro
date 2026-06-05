using Application.DTOs.Productos;

namespace Application.ViewModels.Productos;

public class ProductoListViewModel
{
    public IEnumerable<ProductoSelectDto> Productos { get; set; } = [];
    public int TotalProductos { get; set; }
    public int ProductosActivos { get; set; }
    public int ProductosInactivos { get; set; }
}
