namespace Application.DTOs.DetalleProductos;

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

public class DetalleProductoCreateDto
{
    public int OrdenImportacionId { get; set; }
    public int ProductoId { get; set; }
    public decimal Cantidad { get; set; }
    public decimal PrecioUnitarioFOB { get; set; }
    public decimal MargenDeseado { get; set; } = 0;
}

public class DetalleProductoEditDto
{
    public int Id { get; set; }
    public int OrdenImportacionId { get; set; }
    public decimal Cantidad { get; set; }
    public decimal PrecioUnitarioFOB { get; set; }
    public decimal MargenDeseado { get; set; }
}
