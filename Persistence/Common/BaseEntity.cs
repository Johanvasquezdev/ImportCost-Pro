namespace Persistence.Common;

// Define la clase BaseEntity y agrupa su comportamiento principal.
public abstract class BaseEntity
{
    public int Id { get; set; }
    public bool Activo { get; set; } = true;
}
