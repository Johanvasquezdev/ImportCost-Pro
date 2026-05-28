namespace ImportCost_Pro.Models
{
    // Define la clase ErrorViewModel y agrupa su comportamiento principal.
    public class ErrorViewModel
    {
        public string? RequestId { get; set; }

        public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);
    }
}
