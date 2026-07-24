namespace Application.DTOs.Proveedores;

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
