using Application.DTOs.ConfiguracionImpuestos;

namespace Application.ViewModels.Configuracion;

/// <summary>
/// ViewModel para editar la configuración de impuestos del sistema.
/// Solo existe un único registro de configuración.
/// Contiene el DTO de crear/actualizar configuración + información actual.
/// </summary>
public class ConfiguracionImpuestosViewModel
{
    public ConfiguracionImpuestosSelectDto ConfiguracionActual { get; set; } = new();
    public ConfiguracionImpuestosCreateDto ConfiguracionDto { get; set; } = new();
    public string UltimaActualizacion { get; set; } = string.Empty;
}
