using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using ImportCost_Pro.Features.Accounts;
using Microsoft.AspNetCore.WebUtilities;
using System.Text;

namespace ImportCost_Pro.Controllers;

[Authorize]
[ResponseCache(NoStore=true,Location=ResponseCacheLocation.None)]
public sealed class AccountController(UserManager<AppUser> users, SignInManager<AppUser> signIn, IWebHostEnvironment environment, IConfiguration configuration, AccountEmailSettings mailSettings, IAccountMailSender mailer, AccountEmailThrottle throttle, ILogger<AccountController> logger) : Controller
{
    private bool LocalSignup => environment.IsDevelopment() && configuration.GetValue<bool>("Accounts:AllowLocalSignup") &&
        System.Net.IPAddress.IsLoopback(HttpContext.Connection.RemoteIpAddress ?? System.Net.IPAddress.None);

    private bool MailAvailable=>mailSettings.Available&&(mailSettings.Provider!="file"||System.Net.IPAddress.IsLoopback(HttpContext.Connection.RemoteIpAddress??System.Net.IPAddress.None));
    private bool CanRegister=>LocalSignup||(MailAvailable&&mailSettings.RegistrationEnabled);
    private IActionResult Message(string title,string message)
    {
        ViewData["Title"]=title;ViewData["Message"]=message;
        return View("AccountMessage");
    }
    private static string EncodeToken(string token)=>WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(token));
    private static string? DecodeToken(string? token)
    {
        if(string.IsNullOrEmpty(token)||token.Length>2048)return null;
        try{return Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(token));}
        catch(FormatException){return null;}catch(ArgumentException){return null;}
    }
    private async Task SendAsync(AppUser user,bool confirmation,CancellationToken cancellationToken)
    {
        if(!MailAvailable||string.IsNullOrWhiteSpace(user.Email)||!throttle.TryAcquire(users.NormalizeEmail(user.Email)+(confirmation?":confirm":":reset")))return;
        var token=confirmation?await users.GenerateEmailConfirmationTokenAsync(user):await users.GeneratePasswordResetTokenAsync(user);
        // Tokens stay in a URL fragment, never in HTTP access logs or referrer headers.
        var path=confirmation?"/Account/ConfirmEmail":"/Account/ResetPassword";
        var link=new Uri(mailSettings.PublicOrigin!,path).AbsoluteUri+"#id="+user.Id+"&token="+EncodeToken(token);
        try{await mailer.SendLinkAsync(user.Email,confirmation?"Confirma tu correo":"Restablece tu contraseña",link,cancellationToken);}
        catch(Exception ex) when(ex is System.Net.Mail.SmtpException or HttpRequestException or IOException or OperationCanceledException or InvalidOperationException)
        {logger.LogWarning("Account email delivery failed.");}
    }

    [AllowAnonymous, HttpGet]
    public IActionResult Login(string? returnUrl=null) => View(new LoginInput { ReturnUrl=Url.IsLocalUrl(returnUrl)?returnUrl:null });

    [AllowAnonymous, HttpPost, EnableRateLimiting("account"), RequestSizeLimit(8192)]
    public async Task<IActionResult> Login(LoginInput input)
    {
        if(!ModelState.IsValid) return View(input);
        var result=await signIn.PasswordSignInAsync(input.Email.Trim(),input.Password,isPersistent:false,lockoutOnFailure:true);
        if(result.Succeeded) return Url.IsLocalUrl(input.ReturnUrl) ? LocalRedirect(input.ReturnUrl!) : RedirectToAction("Index","PersonalImport");
        ModelState.AddModelError("","No pudimos iniciar sesión. Verifica tus credenciales e inténtalo más tarde.");
        return View(input);
    }

    [AllowAnonymous, HttpGet]
    public IActionResult Register()
    {
        if(!CanRegister) return View("RegistrationUnavailable");
        return View(new RegistrationInput());
    }
    [AllowAnonymous, HttpPost, EnableRateLimiting("account"), RequestSizeLimit(8192)]
    public async Task<IActionResult> Register(RegistrationInput input,CancellationToken cancellationToken)
    {
        if(!CanRegister) return View("RegistrationUnavailable");
        if(!ModelState.IsValid) return View(input);
        var user=new AppUser{Id=Guid.NewGuid(),UserName=input.Email.Trim(),Email=input.Email.Trim()};
        var result=await users.CreateAsync(user,input.Password);
        if(LocalSignup)
        {
            if(result.Succeeded){await signIn.SignInAsync(user,isPersistent:false);return RedirectToAction("Index","PersonalImport");}
            ModelState.AddModelError("","No pudimos crear la cuenta. Verifica el correo y utiliza una contraseña segura.");return View(input);
        }
        if(result.Succeeded)await SendAsync(user,true,cancellationToken);
        else if(result.Errors.All(e=>e.Code is "DuplicateUserName" or "DuplicateEmail"))
        {
            var existing=await users.FindByEmailAsync(input.Email.Trim());
            if(existing is not null&&!existing.EmailConfirmed)await SendAsync(existing,true,cancellationToken);
        }
        else
        {
            ModelState.AddModelError("","No pudimos crear la cuenta. Revisa el formato del correo y los requisitos de contraseña.");
            return View(input);
        }
        return Message("Revisa tu correo","Si la cuenta puede recibir confirmación, te enviaremos un enlace. Revisa la carpeta de correo no deseado. Puedes solicitar otro enlace desde el inicio de sesión.");
    }
    [AllowAnonymous,HttpGet]
    public IActionResult ResendConfirmation()=>MailAvailable?View(new EmailInput()):View("RegistrationUnavailable");
    [AllowAnonymous,HttpPost,EnableRateLimiting("account-email"),RequestSizeLimit(8192)]
    public async Task<IActionResult> ResendConfirmation(EmailInput input,CancellationToken cancellationToken)
    {
        if(!MailAvailable)return View("RegistrationUnavailable");
        if(!ModelState.IsValid)return View(input);
        var user=await users.FindByEmailAsync(input.Email.Trim());
        if(user is not null&&!user.EmailConfirmed)await SendAsync(user,true,cancellationToken);
        return Message("Revisa tu correo","Si hay una cuenta pendiente de confirmar, recibirás un enlace. Espera unos minutos antes de intentarlo de nuevo.");
    }
    [AllowAnonymous,HttpGet]
    public IActionResult ConfirmEmail()=>MailAvailable?View(new LinkInput()):View("RegistrationUnavailable");
    [AllowAnonymous,HttpPost,EnableRateLimiting("account-email"),RequestSizeLimit(8192)]
    public async Task<IActionResult> ConfirmEmail(LinkInput input)
    {
        if(!MailAvailable)return View("RegistrationUnavailable");
        var token=DecodeToken(input.Token);
        var user=ModelState.IsValid&&token is not null?await users.FindByIdAsync(input.Id.ToString()):null;
        if(user is not null&&!user.EmailConfirmed&&(await users.ConfirmEmailAsync(user,token!)).Succeeded)
            return Message("Correo confirmado","Tu correo está confirmado. Ya puedes iniciar sesión.");
        return Message("Enlace no válido","El enlace ha caducado, ya fue utilizado o no es válido. Puedes solicitar otro desde el inicio de sesión.");
    }
    [AllowAnonymous,HttpGet]
    public IActionResult ForgotPassword()=>MailAvailable?View(new EmailInput()):View("RegistrationUnavailable");
    [AllowAnonymous,HttpPost,EnableRateLimiting("account-email"),RequestSizeLimit(8192)]
    public async Task<IActionResult> ForgotPassword(EmailInput input,CancellationToken cancellationToken)
    {
        if(!MailAvailable)return View("RegistrationUnavailable");
        if(!ModelState.IsValid)return View(input);
        var user=await users.FindByEmailAsync(input.Email.Trim());
        if(user is not null&&user.EmailConfirmed)await SendAsync(user,false,cancellationToken);
        return Message("Revisa tu correo","Si hay una cuenta confirmada para ese correo, recibirás un enlace para cambiar tu contraseña.");
    }
    [AllowAnonymous,HttpGet]
    public IActionResult ResetPassword()=>MailAvailable?View(new ResetPasswordInput()):View("RegistrationUnavailable");
    [AllowAnonymous,HttpPost,EnableRateLimiting("account-email"),RequestSizeLimit(8192)]
    public async Task<IActionResult> ResetPassword(ResetPasswordInput input)
    {
        if(!MailAvailable)return View("RegistrationUnavailable");
        if(!ModelState.IsValid)return View(input);
        var token=DecodeToken(input.Token);
        var user=token is not null?await users.FindByIdAsync(input.Id.ToString()):null;
        if(user is not null&&user.EmailConfirmed&&(await users.ResetPasswordAsync(user,token!,input.Password)).Succeeded)
            return Message("Contraseña actualizada","Ya puedes iniciar sesión con tu nueva contraseña. Las sesiones anteriores dejan de ser válidas.");
        return Message("No se pudo cambiar la contraseña","Revisa los requisitos de contraseña o vuelve a solicitar un enlace. Los enlaces caducan después de una hora.");
    }
    [HttpPost]
    public async Task<IActionResult> Logout()
    {
        await signIn.SignOutAsync();
        return RedirectToAction("Index","Home");
    }
    [HttpGet]
    public async Task<IActionResult> Preferences()
    {
        var user=await users.GetUserAsync(User);
        if(user is null) return Challenge();
        return View(new PreferencesInput{Country=user.PreferredCountry,Currency=user.PreferredCurrency,Courier=user.FavoriteCourier});
    }
    [HttpPost]
    public async Task<IActionResult> Preferences(PreferencesInput input)
    {
        if(!ModelState.IsValid) return View(input);
        var user=await users.GetUserAsync(User);
        if(user is null) return Challenge();
        user.PreferredCountry=input.Country?.Trim();
        user.PreferredCurrency=input.Currency?.Trim();
        user.FavoriteCourier=input.Courier?.Trim();
        if(!(await users.UpdateAsync(user)).Succeeded)
        {
            ModelState.AddModelError("","No se pudo guardar la configuración."); return View(input);
        }
        TempData["Success"]="Preferencias guardadas.";
        return RedirectToAction(nameof(Preferences));
    }
    [AllowAnonymous,HttpGet]
    public IActionResult AccessDenied()
    {
        Response.StatusCode=403;
        return View();
    }
}
