using ImportCost_Pro.Features.PersonalImport;
using Microsoft.AspNetCore.RateLimiting;
using ImportCost_Pro.Features.Accounts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.RateLimiting;
using Application;
using Persistence;

var builder = WebApplication.CreateBuilder(args);
builder.Logging.AddFilter("Microsoft.AspNetCore.Hosting.Diagnostics",LogLevel.Warning);
var mailSettings=AccountEmailSettings.Load(builder.Configuration,builder.Environment);
var proxyTrust=ProxyTrust.Load(builder.Configuration);
ProductionSecurity.Configure(builder,mailSettings,proxyTrust);
builder.Services.AddHttpClient("account-brevo",c=>c.Timeout=TimeSpan.FromSeconds(15))
    .ConfigurePrimaryHttpMessageHandler(()=>new SocketsHttpHandler{AllowAutoRedirect=false,UseCookies=false});
builder.Logging.AddFilter("System.Net.Http.HttpClient.account-brevo",LogLevel.Warning);
builder.Services.AddSingleton<IAccountMailSender,AccountMailSender>();
builder.Services.AddSingleton<AccountEmailThrottle>();
var localSignup=builder.Environment.IsDevelopment()&&builder.Configuration.GetValue<bool>("Accounts:AllowLocalSignup");

builder.Services.AddControllersWithViews(o=>o.Filters.Add(new AutoValidateAntiforgeryTokenAttribute()));
if(!string.Equals(builder.Configuration["DatabaseProvider"]??"PostgreSQL","PostgreSQL",StringComparison.OrdinalIgnoreCase))
    throw new InvalidOperationException("Account-enabled ImportCost requires PostgreSQL.");
builder.Services.AddDbContext<AccountsDbContext>(o=>o.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection"),
    pg=>pg.MigrationsHistoryTable("__EFMigrationsHistory_Accounts","accounts")));
builder.Services.AddIdentity<AppUser,IdentityRole<Guid>>(o=>{
    o.User.RequireUniqueEmail=true;
    o.Password.RequiredLength=12;
    o.Password.RequireUppercase=true; o.Password.RequireLowercase=true;
    o.Password.RequireDigit=true; o.Password.RequireNonAlphanumeric=true;
    o.Lockout.AllowedForNewUsers=true; o.Lockout.MaxFailedAccessAttempts=5; o.Lockout.DefaultLockoutTimeSpan=TimeSpan.FromMinutes(15);
    o.SignIn.RequireConfirmedEmail=!localSignup;
}).AddEntityFrameworkStores<AccountsDbContext>().AddDefaultTokenProviders();
builder.Services.ConfigureApplicationCookie(o=>{
    o.LoginPath="/Account/Login"; o.AccessDeniedPath="/Account/AccessDenied";
    o.Cookie.Name="ImportCost.Auth"; o.Cookie.HttpOnly=true; o.Cookie.SameSite=SameSiteMode.Lax;
    o.Cookie.SecurePolicy=builder.Environment.IsDevelopment()?CookieSecurePolicy.SameAsRequest:CookieSecurePolicy.Always;
    o.Cookie.IsEssential=true;
    o.ExpireTimeSpan=TimeSpan.FromHours(8); o.SlidingExpiration=true;
});
builder.Services.Configure<DataProtectionTokenProviderOptions>(o=>o.TokenLifespan=TimeSpan.FromHours(1));
builder.Services.AddAntiforgery(o=>{
    o.Cookie.HttpOnly=true;o.Cookie.SameSite=SameSiteMode.Strict;
    o.Cookie.SecurePolicy=builder.Environment.IsDevelopment()?CookieSecurePolicy.SameAsRequest:CookieSecurePolicy.Always;
});
builder.Services.Configure<SecurityStampValidatorOptions>(o=>o.ValidationInterval=TimeSpan.Zero);
builder.Services.AddScoped<IAuthorizationHandler,WorkspaceAuthorizationHandler>();
builder.Services.AddAuthorization(o=>o.AddPolicy("Enterprise",policy=>policy.RequireAuthenticatedUser().AddRequirements(new WorkspaceRequirement())));

builder.Services.AddSingleton<ProductLookup>();
builder.Services.AddSingleton<CatalogAdapters>();
builder.Services.AddSingleton<AiProductExtraction>();
builder.Services.AddHttpClient("product-ai",c=>c.Timeout=TimeSpan.FromSeconds(20))
    .ConfigurePrimaryHttpMessageHandler(()=>new SocketsHttpHandler{AllowAutoRedirect=false,UseCookies=false,UseProxy=false});
builder.Logging.AddFilter("System.Net.Http.HttpClient.product-ai",LogLevel.None);
builder.Services.AddSingleton<ExchangeReferences>();
builder.Services.AddRateLimiter(options => {
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    options.AddPolicy("account",http=>RateLimitPartition.GetFixedWindowLimiter(http.Connection.RemoteIpAddress?.ToString()??"unknown",
        _=>new FixedWindowRateLimiterOptions { PermitLimit=20,Window=TimeSpan.FromMinutes(1),QueueLimit=0 }));
    options.AddPolicy("account-email",http=>RateLimitPartition.GetFixedWindowLimiter(http.Connection.RemoteIpAddress?.ToString()??"unknown",
        _=>new FixedWindowRateLimiterOptions { PermitLimit=6,Window=TimeSpan.FromMinutes(1),QueueLimit=0 }));
    options.AddPolicy("reference-rates",http=>RateLimitPartition.GetFixedWindowLimiter(http.Connection.RemoteIpAddress?.ToString()??"unknown",
        _=>new FixedWindowRateLimiterOptions { PermitLimit=20,Window=TimeSpan.FromMinutes(1),QueueLimit=0 }));
    options.AddFixedWindowLimiter("product-lookup", limiter => {
        limiter.PermitLimit = 12;
        limiter.Window = TimeSpan.FromMinutes(1);
        limiter.QueueLimit = 0;
    });
});
//IoC persistence and application
builder.Services.AddApplicationServices();
builder.Services.AddPersistenceServices(builder.Configuration);

var app = builder.Build();
if(!app.Environment.IsDevelopment())
{
    // Force protected key-ring initialization at startup, rather than fail during login.
    _=app.Services.GetRequiredService<Microsoft.AspNetCore.DataProtection.IDataProtectionProvider>()
        .CreateProtector("ImportCostPro.StartupCheck").Protect(new byte[]{1});
}

if(proxyTrust.Standard&&((builder.Configuration.GetSection("Accounts:TrustedProxies").Get<string[]>()??[]).Length+
   (builder.Configuration.GetSection("Accounts:TrustedProxyNetworks").Get<string[]>()??[]).Length>0))app.UseForwardedHeaders();
app.Use(async (context,next)=>{
    context.Response.Headers["X-Content-Type-Options"]="nosniff";
    context.Response.Headers["Referrer-Policy"]="no-referrer";
    context.Response.Headers["X-Frame-Options"]="DENY";
    if(context.Request.Path.Equals("/healthz")&&HttpMethods.IsGet(context.Request.Method))
    {
        context.Response.ContentType="text/plain";await context.Response.WriteAsync("ok");return;
    }
    if(!proxyTrust.Apply(context,mailSettings.PublicOrigin))
    {
        context.Response.StatusCode=400;await context.Response.WriteAsync("Proxy HTTPS no autorizado.");return;
    }
    if(proxyTrust.Gateway)
        context.Response.OnStarting(()=>{
            context.Response.Headers["Cache-Control"]="private, no-store";
            context.Response.Headers["CDN-Cache-Control"]="no-store";
            context.Response.Headers["Vercel-CDN-Cache-Control"]="no-store";
            return Task.CompletedTask;
        });
    if(!app.Environment.IsDevelopment())
    {
        var origin=mailSettings.PublicOrigin!;
        if(!string.Equals(context.Request.Host.Host,origin.Host,StringComparison.OrdinalIgnoreCase))
        {context.Response.StatusCode=400;return;}
        if(!context.Request.IsHttps){context.Response.StatusCode=400;await context.Response.WriteAsync("HTTPS requerido.");return;}
    }
    await next();
});
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler(error=>error.Run(async context=>{context.Response.StatusCode=500;await context.Response.WriteAsync("No se pudo completar la solicitud.");}));
    app.UseHsts();
}

if(app.Environment.IsDevelopment())app.UseHttpsRedirection();
app.UseRouting();
app.UseRateLimiter();

app.UseAuthentication();
app.UseMiddleware<WorkspaceMiddleware>();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(name: "default", pattern: "{controller=Home}/{action=Index}/{id?}").WithStaticAssets();

app.Run();
