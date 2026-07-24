using Application.DTOs.Paises;

namespace Application.ViewModels.Paises;

public class PaisListViewModel
{
    public IEnumerable<PaisSelectDto> Paises { get; set; } = [];
    public int TotalPaises { get; set; }
    public int PaisesActivos { get; set; }
}
