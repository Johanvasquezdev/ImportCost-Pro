using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.DetalleProductos;

// Transporta los datos de consulta de DetalleProducto hacia las vistas y servicios consumidores.
public class DetalleProductoSelectDto
{
    [Required(ErrorMessage = "El identificador del detalle es requerido.")]
    public int Id { get; set; }

    [Required(ErrorMessage = "El producto es requerido.")]
    public int ProductoId { get; set; }

    [Required(ErrorMessage = "El nombre del producto es requerido.")]
    [StringLength(200, ErrorMessage = "El nombre del producto no puede superar 200 caracteres.")]
    public string ProductoNombre { get; set; } = string.Empty;

    public decimal Cantidad { get; set; }

    public decimal PrecioUnitarioFOB { get; set; }

    public decimal MargenDeseado { get; set; }

    public decimal FOBSubtotal { get; set; }
}

// Recibe los datos necesarios para crear un registro de DetalleProducto desde la capa web.
public class DetalleProductoCreateDto
{
    [Required(ErrorMessage = "El producto es requerido.")]
    [Display(Name = "Producto")]
    public int ProductoId { get; set; }

    [Required(ErrorMessage = "La cantidad es requerida.")]
    [Display(Name = "Cantidad")]
    public decimal Cantidad { get; set; }

    [Required(ErrorMessage = "El precio unitario FOB es requerido.")]
    [Display(Name = "Precio unitario FOB")]
    public decimal PrecioUnitarioFOB { get; set; }

    [Display(Name = "Margen deseado (%)")]
    public decimal MargenDeseado { get; set; } = 0;
}

// Recibe los datos necesarios para actualizar un registro existente de DetalleProducto.
public class DetalleProductoEditDto
{
    public int Id { get; set; }

    [Required(ErrorMessage = "La cantidad es requerida.")]
    [Display(Name = "Cantidad")]
    public decimal Cantidad { get; set; }

    [Required(ErrorMessage = "El precio unitario FOB es requerido.")]
    [Display(Name = "Precio unitario FOB")]
    public decimal PrecioUnitarioFOB { get; set; }

    [Display(Name = "Margen deseado (%)")]
    public decimal MargenDeseado { get; set; }
}
