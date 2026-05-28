namespace Persistence.Common;

// Centraliza el identificador y el estado activo que usan las entidades para manejar soft delete.
public abstract class BaseEntity
{
    public int Id { get; set; }
    public bool Activo { get; set; } = true;
}
