using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using ImportCost_Pro.Features.Accounts;

namespace ImportCost_Pro.Controllers;

[Authorize]
[ResponseCache(NoStore=true,Location=ResponseCacheLocation.None)]
public sealed class AccountController(UserManager<AppUser> users, SignInManager<AppUser> signIn, IWebHostEnvironment environment, IConfiguration configuration) : Controller
{
    private bool LocalSignup => environment.IsDevelopment() && configuration.GetValue<bool>("Accounts:AllowLocalSignup") &&
        System.Net.IPAddress.IsLoopback(HttpContext.Connection.RemoteIpAddress ?? System.Net.IPAddress.None);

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
        // No unverified email ownership in production. Enable real registration only after an email-confirmation workflow exists.
        if(!LocalSignup) return View("RegistrationUnavailable");
        return View(new RegistrationInput());
    }
    [AllowAnonymous, HttpPost, EnableRateLimiting("account"), RequestSizeLimit(8192)]
    public async Task<IActionResult> Register(RegistrationInput input)
    {
        if(!LocalSignup) return View("RegistrationUnavailable");
        if(!ModelState.IsValid) return View(input);
        var user=new AppUser{Id=Guid.NewGuid(),UserName=input.Email.Trim(),Email=input.Email.Trim()};
        var result=await users.CreateAsync(user,input.Password);
        if(result.Succeeded)
        {
            await signIn.SignInAsync(user,isPersistent:false);
            return RedirectToAction("Index","PersonalImport");
        }
        ModelState.AddModelError("","No pudimos crear la cuenta. Verifica el correo y utiliza una contraseña segura.");
        return View(input);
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
