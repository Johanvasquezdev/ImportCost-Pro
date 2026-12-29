using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Persistence.Security;

namespace ImportCost_Pro.Features.Accounts;

public sealed class WorkspaceMiddleware(RequestDelegate next)
{
    public async Task InvokeAsync(HttpContext http, AccountsDbContext db, WorkspaceScope scope)
    {
        if (http.User.Identity?.IsAuthenticated == true &&
            Guid.TryParse(http.User.FindFirstValue(ClaimTypes.NameIdentifier),out var userId))
        {
            // Membership is read on every request, so user-controlled cookies and stale role claims cannot confer access.
            var membership = await db.WorkspaceMembers.AsNoTracking().Include(m=>m.Workspace)
                .Where(m=>m.UserId==userId && m.User.ActiveWorkspaceId==m.WorkspaceId)
                .Select(m=>new {m.WorkspaceId,m.Workspace.Name,m.Role})
                .SingleOrDefaultAsync(http.RequestAborted);
            if(membership is not null) scope.Resolve(membership.WorkspaceId,membership.Name,membership.Role);
        }
        await next(http);
    }
}

public sealed class WorkspaceRequirement : IAuthorizationRequirement { }
public sealed class WorkspaceAuthorizationHandler(WorkspaceScope scope) : AuthorizationHandler<WorkspaceRequirement>
{
    protected override Task HandleRequirementAsync(AuthorizationHandlerContext context, WorkspaceRequirement requirement)
    {
        if(scope.HasAccess && context.Resource is HttpContext http &&
            (HttpMethods.IsGet(http.Request.Method) || HttpMethods.IsHead(http.Request.Method) || scope.CanWrite))
            context.Succeed(requirement);
        return Task.CompletedTask;
    }
}
