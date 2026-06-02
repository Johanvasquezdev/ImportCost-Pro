namespace Application.DTOs.Proveedores;

// Transporta los datos de consulta de Proveedor hacia las vistas y servicios consumidores.
public class ProveedorSelectDto
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public int PaisId { get; set; }
    public string PaisNombre { get; set; } = string.Empty;
    public int MonedaId { get; set; }
    public string MonedaNombre { get; set; } = string.Empty;
    public string? Contacto { get; set; }
    public string? Email { get; set; }
    public string? Telefono { get; set; }
    public bool Activo { get; set; }
}

// Recibe los datos necesarios para crear un registro de Proveedor desde la capa web.
public class ProveedorCreateDto
{
    public string Nombre { get; set; } = string.Empty;
    public int PaisId { get; set; }
    public int MonedaId { get; set; }
    public string? Contacto { get; set; }
    public string? Email { get; set; }
    public string? Telefono { get; set; }
    public bool Activo { get; set; } = true;
}

// Recibe los datos necesarios para actualizar un registro existente de Proveedor.
public class ProveedorEditDto
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public int PaisId { get; set; }
    public int MonedaId { get; set; }
    public string? Contacto { get; set; }
    public string? Email { get; set; }
    public string? Telefono { get; set; }
    public bool Activo { get; set; }

    public bool TieneOrdenes { get; set; }
}
