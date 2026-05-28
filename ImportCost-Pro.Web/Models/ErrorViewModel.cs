namespace ImportCost_Pro.Models
{
    // Transporta la informacion de error que se muestra en la vista de errores de MVC.
    public class ErrorViewModel
    {
        public string? RequestId { get; set; }

        public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);
    }
}
