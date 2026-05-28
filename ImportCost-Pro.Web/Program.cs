using Application;
using Application.Contracts.Persistence;
using Microsoft.EntityFrameworkCore;
using Persistence.Context;
using Persistence.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Configura los servicios MVC que usara la aplicacion web.
builder.Services.AddControllersWithViews();

// Configura la conexion a SQL Server y registra el DbContext de persistencia.
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(connectionString));
builder.Services.AddScoped<IImportCostDbContext>(provider => provider.GetRequiredService<AppDbContext>());

// Registra los servicios de aplicacion y el patron Unit of Work.
builder.Services.AddApplicationServices();
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

var app = builder.Build();

// Configura el manejo de errores y HSTS para ambientes que no son desarrollo.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

// Configura el pipeline HTTP basico de seguridad, ruteo y archivos estaticos.
app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

// Define la ruta MVC predeterminada para cargar controladores y acciones.
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

// Inicia la aplicacion web.
app.Run();
