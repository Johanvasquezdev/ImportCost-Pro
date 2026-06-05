using Application.DTOs.DetalleProductos;

namespace Application.ViewModels.DetallesProducto;

public class DetalleProductoListViewModel
{
    public IEnumerable<DetalleProductoSelectDto> Detalles { get; set; } = [];
    public int OrdenId { get; set; }
    public string OrdenNumero { get; set; } = string.Empty;
    public decimal FOBTotal { get; set; }
    public int TotalProductos { get; set; }
}
