using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.ConfiguracionImpuestos;

// Define la clase ConfiguracionImpuestosSelectDto y agrupa su comportamiento principal.
public class ConfiguracionImpuestosSelectDto
{
    [Required(ErrorMessage = "El identificador de la configuracion es requerido.")]
    [Range(1, int.MaxValue, ErrorMessage = "El identificador de la configuracion debe ser mayor que 0.")]
    public int Id { get; set; }

    [Range(0, 100, ErrorMessage = "El porcentaje debe estar entre 0 y 100.")]
    public decimal PorcentajeTasaServicioAduanal { get; set; }

    [Range(0, 100, ErrorMessage = "El porcentaje debe estar entre 0 y 100.")]
    public decimal PorcentajeITBISDefecto { get; set; }

    [Range(0, 100, ErrorMessage = "El porcentaje debe estar entre 0 y 100.")]
    public decimal PorcentajeArancelDefecto { get; set; }
}

// Define la clase ConfiguracionImpuestosCreateDto y agrupa su comportamiento principal.
public class ConfiguracionImpuestosCreateDto
{
    [Required(ErrorMessage = "El porcentaje de tasa de servicio aduanal es requerido.")]
    [Range(0, 100, ErrorMessage = "El porcentaje debe estar entre 0 y 100.")]
    [Display(Name = "Porcentaje de tasa de servicio aduanal (%)")]
    public decimal PorcentajeTasaServicioAduanal { get; set; }

    [Required(ErrorMessage = "El porcentaje de ITBIS por defecto es requerido.")]
    [Range(0, 100, ErrorMessage = "El porcentaje debe estar entre 0 y 100.")]
    [Display(Name = "Porcentaje de ITBIS por defecto (%)")]
    public decimal PorcentajeITBISDefecto { get; set; }

    [Required(ErrorMessage = "El porcentaje de arancel por defecto es requerido.")]
    [Range(0, 100, ErrorMessage = "El porcentaje debe estar entre 0 y 100.")]
    [Display(Name = "Porcentaje de arancel por defecto (%)")]
    public decimal PorcentajeArancelDefecto { get; set; }
}
