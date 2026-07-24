namespace Application.DTOs.Importadores;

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
