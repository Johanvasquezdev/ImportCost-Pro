using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Persistence.Context;
using Persistence.Repositories;
using AppCategoriaArancelariaRepository = Application.Interfaces.ICategoriaArancelariaRepository;
using AppConfiguracionImpuestosRepository = Application.Interfaces.IConfiguracionImpuestosRepository;
using AppDetalleProductoRepository = Application.Interfaces.IDetalleProductoRepository;
using AppGastoImportacionRepository = Application.Interfaces.IGastoImportacionRepository;
using AppImportadorRepository = Application.Interfaces.IImportadorRepository;
using AppLandedCostRepository = Application.Interfaces.ILandedCostRepository;
using AppMonedaRepository = Application.Interfaces.IMonedaRepository;
using AppOrdenImportacionRepository = Application.Interfaces.IOrdenImportacionRepository;
using AppPaisRepository = Application.Interfaces.IPaisRepository;
using AppProductoRepository = Application.Interfaces.IProductoRepository;
using AppProveedorRepository = Application.Interfaces.IProveedorRepository;
using AppTasaCambioRepository = Application.Interfaces.ITasaCambioRepository;

namespace Persistence;

// Centraliza el registro de dependencias de persistencia, DbContext y repositorios.
public static class ServiceExtensions
{
    // Agrega al contenedor los servicios necesarios para acceder a SQL Server y repositorios.
    public static IServiceCollection AddPersistenceServices(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection");

        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(connectionString));

        services.AddScoped<AppPaisRepository, PaisApplicationRepository>();
        services.AddScoped<AppMonedaRepository, MonedaApplicationRepository>();
        services.AddScoped<AppImportadorRepository, ImportadorApplicationRepository>();
        services.AddScoped<AppProveedorRepository, ProveedorApplicationRepository>();
        services.AddScoped<AppProductoRepository, ProductoApplicationRepository>();
        services.AddScoped<AppCategoriaArancelariaRepository, CategoriaArancelariaApplicationRepository>();
        services.AddScoped<AppTasaCambioRepository, TasaCambioApplicationRepository>();
        services.AddScoped<AppOrdenImportacionRepository, OrdenImportacionApplicationRepository>();
        services.AddScoped<AppDetalleProductoRepository, DetalleProductoApplicationRepository>();
        services.AddScoped<AppGastoImportacionRepository, GastoImportacionApplicationRepository>();
        services.AddScoped<AppConfiguracionImpuestosRepository, ConfiguracionImpuestosApplicationRepository>();
        services.AddScoped<AppLandedCostRepository, LandedCostApplicationRepository>();

        return services;
    }
}
