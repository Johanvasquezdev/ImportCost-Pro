using Application.DTOs.Paises;

namespace Application.ViewModels.Paises;

/// <summary>
/// ViewModel para listar países.
/// Contiene lista de países y estadísticas.
/// </summary>
public class PaisListViewModel
{
    public IEnumerable<PaisSelectDto> Paises { get; set; } = [];
    public int TotalPaises { get; set; }
    public int PaisesActivos { get; set; }
}
