namespace Persistence.Security;

// This service is scoped to a single request. Resolve only from verified membership,
// never from URL, request body or an unverified cookie claim.
public sealed class WorkspaceScope
{
    public Guid Id { get; private set; }
    public string? Name { get; private set; }
    public string? Role { get; private set; }
    public bool HasAccess => Id != Guid.Empty && Role is "Owner" or "Editor" or "Viewer";
    public bool CanWrite => HasAccess && Role is "Owner" or "Editor";
    public bool IsOwner => HasAccess && Role == "Owner";

    public void Resolve(Guid id, string name, string role)
    {
        if (Id != Guid.Empty || id == Guid.Empty || role is not ("Owner" or "Editor" or "Viewer"))
            throw new InvalidOperationException("Invalid workspace resolution.");
        Id = id; Name = name; Role = role;
    }
}
