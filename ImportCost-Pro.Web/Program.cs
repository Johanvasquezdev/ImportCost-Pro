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
    o.SignIn.RequireConfirmedEmail=!builder.Environment.IsDevelopment();
}).AddEntityFrameworkStores<AccountsDbContext>().AddDefaultTokenProviders();
builder.Services.ConfigureApplicationCookie(o=>{
    o.LoginPath="/Account/Login"; o.AccessDeniedPath="/Account/AccessDenied";
    o.Cookie.Name="ImportCost.Auth"; o.Cookie.HttpOnly=true; o.Cookie.SameSite=SameSiteMode.Lax;
    o.Cookie.SecurePolicy=builder.Environment.IsDevelopment()?CookieSecurePolicy.SameAsRequest:CookieSecurePolicy.Always;
    o.ExpireTimeSpan=TimeSpan.FromHours(8); o.SlidingExpiration=true;
});
builder.Services.Configure<SecurityStampValidatorOptions>(o=>o.ValidationInterval=TimeSpan.Zero);
builder.Services.AddScoped<IAuthorizationHandler,WorkspaceAuthorizationHandler>();
builder.Services.AddAuthorization(o=>o.AddPolicy("Enterprise",policy=>policy.RequireAuthenticatedUser().AddRequirements(new WorkspaceRequirement())));

builder.Services.AddSingleton<ProductLookup>();
builder.Services.AddSingleton<ExchangeReferences>();
builder.Services.AddRateLimiter(options => {
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    options.AddPolicy("account",http=>RateLimitPartition.GetFixedWindowLimiter(http.Connection.RemoteIpAddress?.ToString()??"unknown",
        _=>new FixedWindowRateLimiterOptions { PermitLimit=20,Window=TimeSpan.FromMinutes(1),QueueLimit=0 }));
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

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler(error=>error.Run(async context=>{context.Response.StatusCode=500;await context.Response.WriteAsync("No se pudo completar la solicitud.");}));
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseRateLimiter();

app.UseAuthentication();
app.UseMiddleware<WorkspaceMiddleware>();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(name: "default", pattern: "{controller=Home}/{action=Index}/{id?}").WithStaticAssets();

app.Run();
