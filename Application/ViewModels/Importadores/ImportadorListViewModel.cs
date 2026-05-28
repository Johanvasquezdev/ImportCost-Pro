using Application.DTOs.Importadores;

namespace Application.ViewModels.Importadores;

/// <summary>
/// ViewModel para listar importadores.
/// Contiene lista de importadores y estadísticas.
/// </summary>
public class ImportadorListViewModel
{
    public IEnumerable<ImportadorSelectDto> Importadores { get; set; } = [];
    public int TotalImportadores { get; set; }
    public int ImportadoresActivos { get; set; }
}
