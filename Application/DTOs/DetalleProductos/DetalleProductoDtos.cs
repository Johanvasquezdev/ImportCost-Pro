using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.DetalleProductos;

// Transporta los datos de consulta de DetalleProducto hacia las vistas y servicios consumidores.
public class DetalleProductoSelectDto
{
    [Required(ErrorMessage = "El identificador del detalle es requerido.")]
    [Range(1, int.MaxValue, ErrorMessage = "El identificador del detalle debe ser mayor que 0.")]
    public int Id { get; set; }

    [Required(ErrorMessage = "El producto es requerido.")]
    [Range(1, int.MaxValue, ErrorMessage = "El identificador del producto debe ser mayor que 0.")]
    public int ProductoId { get; set; }

    [Required(ErrorMessage = "El nombre del producto es requerido.")]
    [StringLength(200, ErrorMessage = "El nombre del producto no puede superar 200 caracteres.")]
    public string ProductoNombre { get; set; } = string.Empty;

    [Range(0.01, double.MaxValue, ErrorMessage = "La cantidad debe ser mayor que 0.")]
    public decimal Cantidad { get; set; }

    [Range(0.01, double.MaxValue, ErrorMessage = "El precio unitario FOB debe ser mayor que 0.")]
    public decimal PrecioUnitarioFOB { get; set; }

    [Range(0, 99.99, ErrorMessage = "El margen debe ser mayor o igual que 0 y menor que 100.")]
    public decimal MargenDeseado { get; set; }

    [Range(0, double.MaxValue, ErrorMessage = "El subtotal FOB debe ser mayor o igual que 0.")]
    public decimal FOBSubtotal { get; set; }
}

// Recibe los datos necesarios para crear un registro de DetalleProducto desde la capa web.
public class DetalleProductoCreateDto
{
    [Required(ErrorMessage = "El producto es requerido.")]
    [Display(Name = "Producto")]
    public int ProductoId { get; set; }

    [Required(ErrorMessage = "La cantidad es requerida.")]
    [Range(0.01, double.MaxValue, ErrorMessage = "La cantidad debe ser mayor que 0.")]
    [Display(Name = "Cantidad")]
    public decimal Cantidad { get; set; }

    [Required(ErrorMessage = "El precio unitario FOB es requerido.")]
    [Range(0.01, double.MaxValue, ErrorMessage = "El precio debe ser mayor que 0.")]
    [Display(Name = "Precio unitario FOB")]
    public decimal PrecioUnitarioFOB { get; set; }

    [Range(0, 99.99, ErrorMessage = "El margen debe ser mayor o igual que 0 y menor que 100.")]
    [Display(Name = "Margen deseado (%)")]
    public decimal MargenDeseado { get; set; } = 0;
}

// Recibe los datos necesarios para actualizar un registro existente de DetalleProducto.
public class DetalleProductoEditDto
{
    public int Id { get; set; }

    [Required(ErrorMessage = "La cantidad es requerida.")]
    [Range(0.01, double.MaxValue, ErrorMessage = "La cantidad debe ser mayor que 0.")]
    [Display(Name = "Cantidad")]
    public decimal Cantidad { get; set; }

    [Required(ErrorMessage = "El precio unitario FOB es requerido.")]
    [Range(0.01, double.MaxValue, ErrorMessage = "El precio debe ser mayor que 0.")]
    [Display(Name = "Precio unitario FOB")]
    public decimal PrecioUnitarioFOB { get; set; }

    [Range(0, 99.99, ErrorMessage = "El margen debe ser mayor o igual que 0 y menor que 100.")]
    [Display(Name = "Margen deseado (%)")]
    public decimal MargenDeseado { get; set; }
}
