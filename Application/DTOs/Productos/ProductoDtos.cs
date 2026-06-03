using Persistence.Common;

namespace Application.DTOs.Productos;

// Transporta los datos de consulta de Producto hacia las vistas y servicios consumidores.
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

// Recibe los datos necesarios para crear un registro de Producto desde la capa web.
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

// Recibe los datos necesarios para actualizar un registro existente de Producto.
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
