using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using ImportCost_Pro.Features.Accounts;
using Persistence.Security;

namespace ImportCost_Pro.Controllers;

[Authorize]
[ResponseCache(NoStore=true,Location=ResponseCacheLocation.None)]
public sealed class WorkspacesController(AccountsDbContext db, WorkspaceScope scope) : Controller
{
    private Guid UserId => Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
    private async Task<WorkspacePage> PageModel() => new(
        await db.WorkspaceMembers.AsNoTracking().Where(m=>m.UserId==UserId)
            .OrderBy(m=>m.Workspace.Name).Select(m=>new MembershipView(m.WorkspaceId,m.Workspace.Name,m.Role)).ToListAsync(),
        scope.HasAccess?scope.Id:null);
    [HttpGet] public async Task<IActionResult> Index() => View(await PageModel());

    [HttpPost,EnableRateLimiting("account")]
    public async Task<IActionResult> Create(NewWorkspaceInput input)
    {
        if(!ModelState.IsValid || string.IsNullOrWhiteSpace(input.Name)) { TempData["Error"]="Nombre de empresa inválido."; return RedirectToAction(nameof(Index)); }
        if(await db.WorkspaceMembers.CountAsync(m=>m.UserId==UserId && m.Role=="Owner")>=10) { TempData["Error"]="Límite de empresas alcanzado.";return RedirectToAction(nameof(Index));}
        var user=await db.Users.SingleAsync(x=>x.Id==UserId);
        var entity=new Workspace{Name=input.Name.Trim()};
        entity.Members.Add(new WorkspaceMember{WorkspaceId=entity.Id,UserId=UserId,Role="Owner"});
        db.Workspaces.Add(entity); user.ActiveWorkspaceId=entity.Id;
        await db.SaveChangesAsync();
        return RedirectToAction("Index","Home");
    }
    [HttpPost]
    public async Task<IActionResult> Select(Guid id)
    {
        if(!await db.WorkspaceMembers.AnyAsync(m=>m.UserId==UserId && m.WorkspaceId==id)) return NotFound();
        var user=await db.Users.SingleAsync(x=>x.Id==UserId); user.ActiveWorkspaceId=id; await db.SaveChangesAsync();
        return RedirectToAction("Index","Home");
    }
    [HttpGet]
    public async Task<IActionResult> Team()
    {
        if(!scope.IsOwner) return Forbid();
        var members=await db.WorkspaceMembers.AsNoTracking().Where(m=>m.WorkspaceId==scope.Id)
            .OrderBy(m=>m.Role).Select(m=>new MemberView(m.UserId,m.User.Email??"",m.Role)).ToListAsync();
        // The one-time token is shown only immediately after creation and not stored in readable DB form.
        return View(new TeamPage(scope.Id,scope.Name!,members,TempData["InviteCode"] as string));
    }
    [HttpPost,EnableRateLimiting("account")]
    public async Task<IActionResult> Invite(string role)
    {
        if(!scope.IsOwner) return Forbid();
        if(role is not ("Editor" or "Viewer")) return BadRequest();
        if(await db.WorkspaceInvitations.CountAsync(x=>x.WorkspaceId==scope.Id && x.UsedAt==null && x.ExpiresAt>DateTimeOffset.UtcNow)>=20)
        { TempData["Error"]="Ya hay 20 invitaciones pendientes."; return RedirectToAction(nameof(Team));}
        var code=Convert.ToHexString(RandomNumberGenerator.GetBytes(32));
        db.WorkspaceInvitations.Add(new WorkspaceInvitation{WorkspaceId=scope.Id,Role=role,TokenHash=Hash(code),ExpiresAt=DateTimeOffset.UtcNow.AddDays(1)});
        await db.SaveChangesAsync();
        TempData["InviteCode"]=code;
        return RedirectToAction(nameof(Team));
    }
    [HttpPost,EnableRateLimiting("account")]
    public async Task<IActionResult> Accept(string code)
    {
        if(string.IsNullOrWhiteSpace(code)||code.Length!=64||!code.All(Uri.IsHexDigit)) return BadRequest();
        var hash=Hash(code.ToUpperInvariant()); var now=DateTimeOffset.UtcNow;
        await using var transaction=await db.Database.BeginTransactionAsync();
        var invitation=await db.WorkspaceInvitations.AsNoTracking().SingleOrDefaultAsync(x=>x.TokenHash==hash && x.UsedAt==null && x.ExpiresAt>now);
        if(invitation is null || invitation.Role is not ("Editor" or "Viewer")) return NotFound();
        if(await db.WorkspaceMembers.AnyAsync(m=>m.UserId==UserId && m.WorkspaceId==invitation.WorkspaceId)) return BadRequest("Ya tienes acceso.");
        // Atomic, single-use token consumption. Membership insert and update are in the same transaction.
        var updated=await db.WorkspaceInvitations.Where(x=>x.Id==invitation.Id && x.UsedAt==null && x.ExpiresAt>now)
            .ExecuteUpdateAsync(s=>s.SetProperty(x=>x.UsedAt,now));
        if(updated!=1) return Conflict();
        db.WorkspaceMembers.Add(new WorkspaceMember{WorkspaceId=invitation.WorkspaceId,UserId=UserId,Role=invitation.Role});
        var user=await db.Users.SingleAsync(x=>x.Id==UserId); user.ActiveWorkspaceId=invitation.WorkspaceId;
        await db.SaveChangesAsync(); await transaction.CommitAsync();
        return RedirectToAction(nameof(Index));
    }
    [HttpPost]
    public async Task<IActionResult> RemoveMember(Guid userId)
    {
        if(!scope.IsOwner) return Forbid();
        var member=await db.WorkspaceMembers.SingleOrDefaultAsync(m=>m.WorkspaceId==scope.Id && m.UserId==userId && m.Role!="Owner");
        if(member is null) return NotFound();
        db.WorkspaceMembers.Remove(member); await db.SaveChangesAsync(); return RedirectToAction(nameof(Team));
    }
    private static string Hash(string code)=>Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(code)));
}
