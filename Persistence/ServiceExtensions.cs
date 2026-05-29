using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Persistence.Context;
using Persistence.Interfaces;
using Persistence.Repositories;
using Persistence.Repositories.ApplicationRepositories;
using AppCategoriaArancelariaRepository = Application.Contracts.Persistence.ICategoriaArancelariaRepository;
using AppConfiguracionImpuestosRepository = Application.Contracts.Persistence.IConfiguracionImpuestosRepository;
using AppDetalleProductoRepository = Application.Contracts.Persistence.IDetalleProductoRepository;
using AppGastoImportacionRepository = Application.Contracts.Persistence.IGastoImportacionRepository;
using AppImportadorRepository = Application.Contracts.Persistence.IImportadorRepository;
using AppLandedCostRepository = Application.Contracts.Persistence.ILandedCostRepository;
using AppMonedaRepository = Application.Contracts.Persistence.IMonedaRepository;
using AppOrdenImportacionRepository = Application.Contracts.Persistence.IOrdenImportacionRepository;
using AppPaisRepository = Application.Contracts.Persistence.IPaisRepository;
using AppProductoRepository = Application.Contracts.Persistence.IProductoRepository;
using AppProveedorRepository = Application.Contracts.Persistence.IProveedorRepository;
using AppTasaCambioRepository = Application.Contracts.Persistence.ITasaCambioRepository;

namespace Persistence;

// Centraliza el registro de dependencias de persistencia, DbContext, UnitOfWork y repositorios.
public static class ServiceExtensions
{
    // Agrega al contenedor los servicios necesarios para acceder a SQL Server y repositorios.
    public static IServiceCollection AddPersistenceServices(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection");

        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(connectionString));

        services.AddScoped<IUnitOfWork, UnitOfWork>();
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
