using Application.DTOs.OrdenesImportacion;

namespace Application.ViewModels.Ordenes;

public class OrdenImportacionListViewModel
{
    public IEnumerable<OrdenImportacionSelectDto> Ordenes { get; set; } = [];
    public int TotalOrdenes { get; set; }
    public int OrdenesAbiertas { get; set; }
    public int OrdenesCalculadas { get; set; }
    public int OrdenesCerradas { get; set; }
    public int OrdenesCanceladas { get; set; }
}
