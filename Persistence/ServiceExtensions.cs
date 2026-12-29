using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Persistence.Context;
using Persistence.Security;
using Persistence.Repositories;
using Persistence.Repositories.Interfaces;

namespace Persistence;

public static class ServiceExtensions
{
    public static IServiceCollection AddPersistenceServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddScoped<WorkspaceScope>();
        var provider = configuration["DatabaseProvider"] ?? "PostgreSQL";
        if (!provider.Equals("PostgreSQL", StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException("Account-enabled ImportCost requires PostgreSQL.");
        var connectionString = configuration.GetConnectionString("DefaultConnection");
        if (string.IsNullOrWhiteSpace(connectionString))
            throw new InvalidOperationException("Configure the PostgreSQL connection explicitly.");
        services.AddDbContext<AppDbContext>(options => options.UseNpgsql(connectionString, m =>
        {
            m.MigrationsAssembly(typeof(AppDbContext).Assembly.FullName);
            m.MigrationsHistoryTable("__EFMigrationsHistory_Postgres");
        }));

        services.AddScoped<IPaisRepository, PaisRepository>();
        services.AddScoped<IMonedaRepository, MonedaRepository>();
        services.AddScoped<IImportadorRepository, ImportadorRepository>();
        services.AddScoped<IProveedorRepository, ProveedorRepository>();
        services.AddScoped<IProductoRepository, ProductoRepository>();
        services.AddScoped<ICategoriaArancelariaRepository, CategoriaArancelariaRepository>();
        services.AddScoped<ITasaCambioRepository, TasaCambioRepository>();
        services.AddScoped<IOrdenImportacionRepository, OrdenImportacionRepository>();
        services.AddScoped<IDetalleProductoRepository, DetalleProductoRepository>();
        services.AddScoped<IGastoImportacionRepository, GastoImportacionRepository>();
        services.AddScoped<IConfiguracionImpuestosRepository, ConfiguracionImpuestosRepository>();
        services.AddScoped<ILandedCostRepository, LandedCostRepository>();
        services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        return services;
    }
}
