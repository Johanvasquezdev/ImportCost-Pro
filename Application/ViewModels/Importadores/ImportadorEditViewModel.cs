using Application.DTOs.Importadores;
using Application.DTOs.Paises;

namespace Application.ViewModels.Importadores;

/// <summary>
/// ViewModel para editar un importador existente.
/// Contiene el DTO de editar importador + lista de países.
/// </summary>
public class ImportadorEditViewModel
{
    public ImportadorEditDto ImportadorDto { get; set; } = new();
    public IEnumerable<PaisSelectDto> Paises { get; set; } = [];
}
