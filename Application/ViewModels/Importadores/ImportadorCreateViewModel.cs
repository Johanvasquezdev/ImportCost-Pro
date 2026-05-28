using Application.DTOs.Importadores;
using Application.DTOs.Paises;

namespace Application.ViewModels.Importadores;

/// <summary>
/// ViewModel para crear un nuevo importador.
/// Contiene el DTO de crear importador + lista de países.
/// </summary>
public class ImportadorCreateViewModel
{
    public ImportadorCreateDto ImportadorDto { get; set; } = new();
    public IEnumerable<PaisSelectDto> Paises { get; set; } = [];
}
