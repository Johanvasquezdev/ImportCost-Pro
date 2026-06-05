using Application.DTOs.Importadores;

namespace Application.ViewModels.Importadores;

public class ImportadorListViewModel
{
    public IEnumerable<ImportadorSelectDto> Importadores { get; set; } = [];
    public int TotalImportadores { get; set; }
    public int ImportadoresActivos { get; set; }
}
