using Application.Contracts;
using Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Application;

public static class ServiceExtensions
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddScoped<IPaisService, PaisService>();
        services.AddScoped<IMonedaService, MonedaService>();
        services.AddScoped<IImportadorService, ImportadorService>();
        services.AddScoped<IProveedorService, ProveedorService>();
        services.AddScoped<IProductoService, ProductoService>();
        services.AddScoped<ICategoriaArancelariaService, CategoriaArancelariaService>();
        services.AddScoped<ITasaCambioService, TasaCambioService>();
        services.AddScoped<IOrdenImportacionService, OrdenImportacionService>();
        services.AddScoped<IDetalleProductoService, DetalleProductoService>();
        services.AddScoped<IGastoImportacionService, GastoImportacionService>();
        services.AddScoped<IConfiguracionImpuestosService, ConfiguracionImpuestosService>();
        services.AddScoped<ILandedCostService, LandedCostService>();

        return services;
    }
}
