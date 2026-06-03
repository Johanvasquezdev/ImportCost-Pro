namespace Application.DTOs.Importadores;

// Transporta los datos de consulta de Importador hacia las vistas y servicios consumidores.
public class ImportadorSelectDto
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string RNC { get; set; } = string.Empty;
    public int PaisId { get; set; }
    public string PaisNombre { get; set; } = string.Empty;
    public string? Telefono { get; set; }
    public string? Email { get; set; }
    public string? Direccion { get; set; }
    public bool Activo { get; set; }
    public bool Activa { get => Activo; set => Activo = value; }
}

// Recibe los datos necesarios para crear un registro de Importador desde la capa web.
public class ImportadorCreateDto
{
    public string Nombre { get; set; } = string.Empty;
    public string RNC { get; set; } = string.Empty;
    public int PaisId { get; set; }
    public string? Telefono { get; set; }
    public string? Email { get; set; }
    public string? Direccion { get; set; }
    public bool Activo { get; set; } = true;
}

// Recibe los datos necesarios para actualizar un registro existente de Importador.
public class ImportadorEditDto
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string RNC { get; set; } = string.Empty;
    public int PaisId { get; set; }
    public string? Telefono { get; set; }
    public string? Email { get; set; }
    public string? Direccion { get; set; }
    public bool Activo { get; set; }
}
