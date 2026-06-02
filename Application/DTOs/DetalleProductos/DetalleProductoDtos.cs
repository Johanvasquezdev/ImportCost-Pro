namespace Application.DTOs.DetalleProductos;

// Transporta los datos de consulta de DetalleProducto hacia las vistas y servicios consumidores.
public class DetalleProductoSelectDto
{
    public int Id { get; set; }
    public int OrdenImportacionId { get; set; }
    public int ProductoId { get; set; }
    public string ProductoNombre { get; set; } = string.Empty;

    public decimal Cantidad { get; set; }

    public decimal PrecioUnitarioFOB { get; set; }

    public decimal MargenDeseado { get; set; }

    public decimal FOBSubtotal { get; set; }
}

// Recibe los datos necesarios para crear un registro de DetalleProducto desde la capa web.
public class DetalleProductoCreateDto
{
    public int OrdenImportacionId { get; set; }
    public int ProductoId { get; set; }
    public decimal Cantidad { get; set; }
    public decimal PrecioUnitarioFOB { get; set; }
    public decimal MargenDeseado { get; set; } = 0;
}

// Recibe los datos necesarios para actualizar un registro existente de DetalleProducto.
public class DetalleProductoEditDto
{
    public int Id { get; set; }
    public int OrdenImportacionId { get; set; }
    public decimal Cantidad { get; set; }
    public decimal PrecioUnitarioFOB { get; set; }
    public decimal MargenDeseado { get; set; }
}
