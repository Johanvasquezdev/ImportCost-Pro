namespace Persistence.Common;

public abstract class BaseEntity
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public bool EstaActivo { get; set; } = true;
}
