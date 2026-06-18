using GraphqlDataService.Services;
using GraphqlDataService.Services.Contracts;

namespace GraphqlDataService.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddProductServices(this IServiceCollection services)
    {
        services.AddScoped<IProductService, ProductService>();
        services.AddScoped<IProductExportService, ProductExportService>();
        services.AddScoped<IExportDownloadService, ExportDownloadService>();
        services.AddHostedService<ExportCleanupService>();
        return services;
    }
}
