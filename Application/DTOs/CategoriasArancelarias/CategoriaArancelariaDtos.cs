using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.CategoriasArancelarias;

// Transporta los datos de consulta de CategoriaArancelaria hacia las vistas y servicios consumidores.
public class CategoriaArancelariaSelectDto
{
    [Required(ErrorMessage = "El identificador de la categoría es requerido.")]
    [Range(1, int.MaxValue, ErrorMessage = "El identificador de la categoría debe ser mayor que 0.")]
    public int Id { get; set; }

    [Required(ErrorMessage = "El nombre es requerido.")]
    [StringLength(150, ErrorMessage = "El nombre no puede superar 150 caracteres.")]
    public string Nombre { get; set; } = string.Empty;

    [Required(ErrorMessage = "El código es requerido.")]
    [StringLength(30, ErrorMessage = "El código no puede superar 30 caracteres.")]
    public string Codigo { get; set; } = string.Empty;

    [Range(0, 100, ErrorMessage = "El porcentaje de arancel debe estar entre 0 y 100.")]
    public decimal PorcentajeArancel { get; set; }

    [Required(ErrorMessage = "La configuracion de ITBIS es requerida.")]
    public bool AplicaITBIS { get; set; }

    [Range(0, 100, ErrorMessage = "El porcentaje de ITBIS debe estar entre 0 y 100.")]
    public decimal PorcentajeITBIS { get; set; }

    [Required(ErrorMessage = "La configuracion de impuesto selectivo es requerida.")]
    public bool AplicaImpuestoSelectivo { get; set; }

    [Range(0, 100, ErrorMessage = "El porcentaje de impuesto selectivo debe estar entre 0 y 100.")]
    public decimal PorcentajeImpuestoSelectivo { get; set; }
}

// Recibe los datos necesarios para crear un registro de CategoriaArancelaria desde la capa web.
public class CategoriaArancelariaCreateDto
{
    [Required(ErrorMessage = "El nombre es requerido.")]
    [StringLength(150)]
    [Display(Name = "Nombre")]
    public string Nombre { get; set; } = string.Empty;

    [Required(ErrorMessage = "El código es requerido.")]
    [StringLength(30)]
    [Display(Name = "Código")]
    public string Codigo { get; set; } = string.Empty;

    [Required(ErrorMessage = "El porcentaje de arancel es requerido.")]
    [Range(0, 100, ErrorMessage = "El porcentaje de arancel debe estar entre 0 y 100.")]
    [Display(Name = "Porcentaje de arancel (%)")]
    public decimal PorcentajeArancel { get; set; }

    [Display(Name = "Aplica ITBIS")]
    public bool AplicaITBIS { get; set; }

    [Range(0, 100, ErrorMessage = "El porcentaje de ITBIS debe estar entre 0 y 100.")]
    [Display(Name = "Porcentaje de ITBIS (%)")]
    public decimal PorcentajeITBIS { get; set; }

    [Display(Name = "Aplica impuesto selectivo")]
    public bool AplicaImpuestoSelectivo { get; set; }

    [Range(0, 100, ErrorMessage = "El porcentaje de impuesto selectivo debe estar entre 0 y 100.")]
    [Display(Name = "Porcentaje de impuesto selectivo (%)")]
    public decimal PorcentajeImpuestoSelectivo { get; set; }

    [Display(Name = "Activa")]
    public bool Activa { get; set; } = true;
}

// Recibe los datos necesarios para actualizar un registro existente de CategoriaArancelaria.
public class CategoriaArancelariaEditDto
{
    public int Id { get; set; }

    [Required(ErrorMessage = "El nombre es requerido.")]
    [StringLength(150)]
    [Display(Name = "Nombre")]
    public string Nombre { get; set; } = string.Empty;

    [Required(ErrorMessage = "El código es requerido.")]
    [StringLength(30)]
    [Display(Name = "Código")]
    public string Codigo { get; set; } = string.Empty;

    [Required(ErrorMessage = "El porcentaje de arancel es requerido.")]
    [Range(0, 100, ErrorMessage = "El porcentaje de arancel debe estar entre 0 y 100.")]
    [Display(Name = "Porcentaje de arancel (%)")]
    public decimal PorcentajeArancel { get; set; }

    [Display(Name = "Aplica ITBIS")]
    public bool AplicaITBIS { get; set; }

    [Range(0, 100, ErrorMessage = "El porcentaje de ITBIS debe estar entre 0 y 100.")]
    [Display(Name = "Porcentaje de ITBIS (%)")]
    public decimal PorcentajeITBIS { get; set; }

    [Display(Name = "Aplica impuesto selectivo")]
    public bool AplicaImpuestoSelectivo { get; set; }

    [Range(0, 100, ErrorMessage = "El porcentaje de impuesto selectivo debe estar entre 0 y 100.")]
    [Display(Name = "Porcentaje de impuesto selectivo (%)")]
    public decimal PorcentajeImpuestoSelectivo { get; set; }

    [Display(Name = "Activa")]
    public bool Activa { get; set; }

    public bool EstaEnUso { get; set; }
}
