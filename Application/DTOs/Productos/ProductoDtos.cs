using Persistence.Common;

namespace Application.DTOs.Productos;

public class ProductoSelectDto
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Codigo { get; set; } = string.Empty;
    public string? Descripcion { get; set; }
    public int CategoriaArancelariaId { get; set; }
    public string NombreCategoriaArancelaria { get; set; } = string.Empty;
    public bool Activo { get; set; }

    public decimal Peso { get; set; }

    public decimal? Largo { get; set; }

    public decimal? Ancho { get; set; }

    public decimal? Alto { get; set; }
    public UnidadMedida UnidadMedida { get; set; }
}

public class ProductoCreateDto
{
    public string Nombre { get; set; } = string.Empty;
    public string Codigo { get; set; } = string.Empty;
    public string? Descripcion { get; set; }
    public int CategoriaArancelariaId { get; set; }
    public UnidadMedida UnidadMedida { get; set; }
    public decimal Peso { get; set; }
    public decimal? Largo { get; set; }
    public decimal? Ancho { get; set; }
    public decimal? Alto { get; set; }
    public bool Activo { get; set; } = true;
}

public class ProductoEditDto
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Codigo { get; set; } = string.Empty;
    public string? Descripcion { get; set; }
    public int CategoriaArancelariaId { get; set; }
    public UnidadMedida UnidadMedida { get; set; }
    public decimal Peso { get; set; }
    public decimal? Largo { get; set; }
    public decimal? Ancho { get; set; }
    public decimal? Alto { get; set; }
    public bool Activo { get; set; }
}
