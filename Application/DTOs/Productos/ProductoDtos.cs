using System.ComponentModel.DataAnnotations;
using Application.Common;

namespace Application.DTOs.Productos;

// Transporta los datos de consulta de Producto hacia las vistas y servicios consumidores.
public class ProductoSelectDto
{
    [Required(ErrorMessage = "El identificador del producto es requerido.")]
    public int Id { get; set; }

    [Required(ErrorMessage = "El nombre del producto es requerido.")]
    [StringLength(200, ErrorMessage = "El nombre no puede superar 200 caracteres.")]
    public string Nombre { get; set; } = string.Empty;

    [Required(ErrorMessage = "El código o referencia es requerido.")]
    [StringLength(50, ErrorMessage = "El código no puede superar 50 caracteres.")]
    public string Codigo { get; set; } = string.Empty;

    public decimal Peso { get; set; }

    public decimal? Largo { get; set; }

    public decimal? Ancho { get; set; }

    public decimal? Alto { get; set; }

    [Required(ErrorMessage = "La unidad de medida es requerida.")]
    public UnidadMedida UnidadMedida { get; set; }
}

// Recibe los datos necesarios para crear un registro de Producto desde la capa web.
public class ProductoCreateDto
{
    [Required(ErrorMessage = "El nombre del producto es requerido.")]
    [StringLength(200)]
    [Display(Name = "Nombre del producto")]
    public string Nombre { get; set; } = string.Empty;

    [Required(ErrorMessage = "El código o referencia es requerido.")]
    [StringLength(50)]
    [Display(Name = "Código / Referencia")]
    public string Codigo { get; set; } = string.Empty;

    [StringLength(500)]
    [Display(Name = "Descripción")]
    public string? Descripcion { get; set; }

    [Required(ErrorMessage = "La categoría arancelaria es requerida.")]
    [Display(Name = "Categoría arancelaria")]
    public int CategoriaArancelariaId { get; set; }

    [Required(ErrorMessage = "La unidad de medida es requerida.")]
    [Display(Name = "Unidad de medida")]
    public UnidadMedida UnidadMedida { get; set; }

    [Display(Name = "Peso (kg)")]
    public decimal Peso { get; set; }

    [Display(Name = "Largo (cm)")]
    public decimal? Largo { get; set; }

    [Display(Name = "Ancho (cm)")]
    public decimal? Ancho { get; set; }

    [Display(Name = "Alto (cm)")]
    public decimal? Alto { get; set; }

    [Display(Name = "Activo")]
    public bool Activo { get; set; } = true;
}

// Recibe los datos necesarios para actualizar un registro existente de Producto.
public class ProductoEditDto
{
    public int Id { get; set; }

    [Required(ErrorMessage = "El nombre del producto es requerido.")]
    [StringLength(200)]
    [Display(Name = "Nombre del producto")]
    public string Nombre { get; set; } = string.Empty;

    [Required(ErrorMessage = "El código o referencia es requerido.")]
    [StringLength(50)]
    [Display(Name = "Código / Referencia")]
    public string Codigo { get; set; } = string.Empty;

    [StringLength(500)]
    [Display(Name = "Descripción")]
    public string? Descripcion { get; set; }

    [Required(ErrorMessage = "La categoría arancelaria es requerida.")]
    [Display(Name = "Categoría arancelaria")]
    public int CategoriaArancelariaId { get; set; }

    [Required(ErrorMessage = "La unidad de medida es requerida.")]
    [Display(Name = "Unidad de medida")]
    public UnidadMedida UnidadMedida { get; set; }

    [Display(Name = "Peso (kg)")]
    public decimal Peso { get; set; }

    [Display(Name = "Largo (cm)")]
    public decimal? Largo { get; set; }

    [Display(Name = "Ancho (cm)")]
    public decimal? Ancho { get; set; }

    [Display(Name = "Alto (cm)")]
    public decimal? Alto { get; set; }

    [Display(Name = "Activo")]
    public bool Activo { get; set; }
}
