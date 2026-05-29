using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.ConfiguracionImpuestos;

// Transporta los datos de consulta de ConfiguracionImpuestos hacia las vistas y servicios consumidores.
public class ConfiguracionImpuestosSelectDto
{
    [Required(ErrorMessage = "El identificador de la configuracion es requerido.")]
    public int Id { get; set; }

    public decimal PorcentajeTasaServicioAduanal { get; set; }

    public decimal PorcentajeITBISDefecto { get; set; }

    public decimal PorcentajeArancelDefecto { get; set; }
}

// Recibe los datos necesarios para crear un registro de ConfiguracionImpuestos desde la capa web.
public class ConfiguracionImpuestosCreateDto
{
    [Required(ErrorMessage = "El porcentaje de tasa de servicio aduanal es requerido.")]
    [Display(Name = "Porcentaje de tasa de servicio aduanal (%)")]
    public decimal PorcentajeTasaServicioAduanal { get; set; }

    [Required(ErrorMessage = "El porcentaje de ITBIS por defecto es requerido.")]
    [Display(Name = "Porcentaje de ITBIS por defecto (%)")]
    public decimal PorcentajeITBISDefecto { get; set; }

    [Required(ErrorMessage = "El porcentaje de arancel por defecto es requerido.")]
    [Display(Name = "Porcentaje de arancel por defecto (%)")]
    public decimal PorcentajeArancelDefecto { get; set; }
}
