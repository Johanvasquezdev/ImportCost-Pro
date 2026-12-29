using System.ComponentModel.DataAnnotations;

namespace ImportCost_Pro.Features.Accounts;

public sealed class LoginInput
{
    [Required, EmailAddress, StringLength(254)] public string Email { get; set; } = "";
    [Required, StringLength(128)] public string Password { get; set; } = "";
    public string? ReturnUrl { get; set; }
}
public sealed class RegistrationInput
{
    [Required, EmailAddress, StringLength(254)] public string Email { get; set; } = "";
    [Required, StringLength(128, MinimumLength=12), DataType(DataType.Password)] public string Password { get; set; } = "";
    [Required, Compare(nameof(Password)), DataType(DataType.Password)] public string ConfirmPassword { get; set; } = "";
}
public sealed class PreferencesInput
{
    [RegularExpression("^[A-Z]{2}$"), StringLength(2)] public string? Country { get; set; }
    [RegularExpression("^[A-Z]{3}$"), StringLength(3)] public string? Currency { get; set; }
    [StringLength(120)] public string? Courier { get; set; }
}
public sealed class NewWorkspaceInput
{
    [Required, StringLength(120)] public string Name { get; set; } = "";
}
public sealed record MembershipView(Guid Id, string Name, string Role);
public sealed record WorkspacePage(IReadOnlyList<MembershipView> Memberships,Guid? ActiveId);
public sealed record MemberView(Guid UserId,string Email,string Role);
public sealed record TeamPage(Guid WorkspaceId,string Name,IReadOnlyList<MemberView> Members,string? InviteCode);

public sealed class EmailInput
{
    [Required,EmailAddress,StringLength(254)] public string Email {get;set;}="";
}
public class LinkInput
{
    public Guid Id {get;set;}
    [Required,StringLength(2048)] public string Token {get;set;}="";
}
public sealed class ResetPasswordInput:LinkInput
{
    [Required,StringLength(128,MinimumLength=12),DataType(DataType.Password)] public string Password {get;set;}="";
    [Required,Compare(nameof(Password)),DataType(DataType.Password),StringLength(128)] public string ConfirmPassword {get;set;}="";
}
