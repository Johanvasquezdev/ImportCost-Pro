# Setup Guide - ImportCost Pro

## Configuración Completa del Proyecto

### 1. Instalar NuGet Packages en el Web Project

El web project necesita Entity Framework Core y las referencias a Application y Persistence.

```bash
# En la carpeta del web project
dotnet add package Microsoft.EntityFrameworkCore
dotnet add package Microsoft.EntityFrameworkCore.SqlServer
dotnet add package Microsoft.EntityFrameworkCore.Design
```

### 2. Configurar appsettings.json

En `appsettings.json` del web project, agregar la cadena de conexión:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=.;Database=ImportCostProDb;Integrated Security=true;TrustServerCertificate=true;"
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information"
    }
  },
  "AllowedHosts": "*"
}
```

### 3. Actualizar Program.cs en el Web Project

```csharp
using Application;
using Microsoft.EntityFrameworkCore;
using Persistence.Context;

var builder = WebApplicationBuilder.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// Add Entity Framework Core
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(connectionString));

// Add Application Services
builder.Services.AddApplicationServices();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
```

### 4. Crear la Base de Datos

```bash
# En la carpeta raíz del proyecto
dotnet ef migrations add InitialCreate --project Persistence --startup-project "ImportCost-Pro.Web"
dotnet ef database update --project Persistence --startup-project "ImportCost-Pro.Web"
```

### 5. Usar los Servicios en Controllers/Razor Pages

#### En Razor Pages:

```csharp
using Application.contracts;
using Application.DTOs.Paises;

namespace ImportCost_Pro.Pages
{
    public class PaisesModel : PageModel
    {
        private readonly IPaisService _paisService;

        public PaisesModel(IPaisService paisService)
        {
            _paisService = paisService;
        }

        public IList<PaisSelectDto> Paises { get; set; } = new List<PaisSelectDto>();

        public async Task OnGetAsync()
        {
            var result = await _paisService.ObtenerTodos();
            if (result.Success)
            {
                Paises = result.Data?.ToList() ?? new();
            }
        }

        public async Task<IActionResult> OnPostCrearAsync(PaisCreateDto dto)
        {
            var result = await _paisService.CrearAsync(dto);
            if (!result.Success)
            {
                ModelState.AddModelError(string.Empty, result.ErrorMessage);
                return Page();
            }
            return RedirectToPage();
        }
    }
}
```

#### En Controllers (MVC):

```csharp
using Application.contracts;
using Application.DTOs.Monedas;
using Microsoft.AspNetCore.Mvc;

public class MonedasController : Controller
{
    private readonly IMonedaService _monedaService;

    public MonedasController(IMonedaService monedaService)
    {
        _monedaService = monedaService;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var result = await _monedaService.ObtenerTodas();
        if (!result.Success)
        {
            TempData["Error"] = result.ErrorMessage;
            return View(new List<MonedaSelectDto>());
        }
        return View(result.Data);
    }

    [HttpPost]
    public async Task<IActionResult> Create(MonedaCreateDto dto)
    {
        if (!ModelState.IsValid)
            return View(dto);

        var result = await _monedaService.CrearAsync(dto);
        if (!result.Success)
        {
            ModelState.AddModelError(string.Empty, result.ErrorMessage);
            return View(dto);
        }

        TempData["Success"] = "Moneda creada exitosamente";
        return RedirectToAction(nameof(Index));
    }
}
```

## Estructura del Proyecto Completo

```
ImportCost-Pro/
├── Application/                  ← Lógica de negocio
│   ├── Common/
│   ├── contracts/               ← Interfaces de servicios
│   ├── DTOs/                    ← Data Transfer Objects
│   ├── Services/                ← Implementación de servicios
│   └── ServiceExtensions.cs     ← Registro de DI
│
├── Persistence/                 ← Acceso a datos
│   ├── Context/
│   │   └── AppDbContext.cs      ← DbContext
│   └── Entities/                ← Entidades de BD
│
└── ImportCost-Pro.Web/          ← Presentación (Razor Pages)
    ├── Program.cs               ← Configuración
    ├── appsettings.json         ← Configuración
    ├── Pages/
    └── Controllers/
```

## Flujo de Datos

```
Usuario → View/Page → PageModel/Controller → Service Interface
                                                    ↓
                                            Service Implementation
                                                    ↓
                                            AppDbContext (EF Core)
                                                    ↓
                                            SQL Server Database
```

## Ejemplo Completo: Crear un Pais

### 1. En la Page (Razor Pages)

```csharp
public class CrearPaisModel : PageModel
{
    private readonly IPaisService _paisService;

    [BindProperty]
    public PaisCreateDto Pais { get; set; }

    public async Task<IActionResult> OnPostAsync()
    {
        var result = await _paisService.CrearAsync(Pais);
        if (!result.Success)
        {
            ModelState.AddModelError(string.Empty, result.ErrorMessage);
            return Page();
        }
        return RedirectToPage("Index");
    }
}
```

### 2. En el Service (Application)

```csharp
public async Task<ServiceResult<PaisSelectDto>> CrearAsync(PaisCreateDto dto)
{
    // Validar duplicado
    var existe = await _context.Paises
        .AnyAsync(p => p.CodigoISO == dto.CodigoISO.ToUpper());

    if (existe)
        return ServiceResult<PaisSelectDto>.Fail(
            "Ya existe un país registrado con este código ISO.");

    // Crear entidad
    var pais = new Pais 
    { 
        Nombre = dto.Nombre, 
        CodigoISO = dto.CodigoISO.ToUpper(), 
        Activo = dto.Activo 
    };

    _context.Paises.Add(pais);
    await _context.SaveChangesAsync();

    return ServiceResult<PaisSelectDto>.Ok(new PaisSelectDto 
    { 
        Id = pais.Id, 
        Nombre = pais.Nombre, 
        CodigoISO = pais.CodigoISO, 
        Activo = pais.Activo 
    });
}
```

### 3. La Base de Datos (Persistence)

La tabla `Paises` se crea automáticamente con Entity Framework Core:

```sql
CREATE TABLE Paises (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Nombre NVARCHAR(100) NOT NULL,
    CodigoISO NVARCHAR(3) NOT NULL UNIQUE,
    Activo BIT NOT NULL
)
```

## Próximos Pasos

1. ✅ Crear las migraciones iniciales
2. ✅ Actualizar la base de datos
3. ⏳ Implementar los métodos en los servicios
4. ⏳ Crear las Razor Pages o Controllers
5. ⏳ Crear las vistas

## Troubleshooting

### Error: "The type or namespace name 'AppDbContext' could not be found"
**Solución**: Asegúrate de:
- Tener la referencia a Persistence en el csproj del web project
- Hacer `dotnet restore`

### Error en migraciones: "The term 'dotnet' is not recognized"
**Solución**: Instalar .NET SDK (requiere net10.0)

### La base de datos no se actualiza
**Solución**: Ejecutar:
```bash
dotnet ef database update --force
```
