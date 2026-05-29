using ImportCost_Pro.Extensions;

var builder = WebApplication.CreateBuilder(args);

// Configura los servicios MVC que usara la aplicacion web.
builder.Services.AddControllersWithViews();

// Registra las dependencias principales de Application y Persistence.
builder.Services.AddImportCostProDependencies(builder.Configuration);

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
