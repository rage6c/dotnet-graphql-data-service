using GraphqlDataService.Configuration;

namespace GraphqlDataService.Extensions;

public static class ConfigurationExtensions
{
    public static IServiceCollection AddValidatedConfiguration(
        this IServiceCollection services,
        IConfiguration configuration,
        IHostEnvironment environment)
    {
        var graphqlConfig = configuration
            .GetSection("Graphql")
            .Get<GraphqlConfig>() ?? new GraphqlConfig();

        if (graphqlConfig.MaxExecutionDepth is < 1 or > 30)
        {
            throw new InvalidOperationException("Graphql:MaxExecutionDepth must be between 1 and 30.");
        }

        if (graphqlConfig.MaxPageSize is < 1 or > 500)
        {
            throw new InvalidOperationException("Graphql:MaxPageSize must be between 1 and 500.");
        }

        if (!environment.IsDevelopment() && graphqlConfig.EnableSchemaIntrospection)
        {
            throw new InvalidOperationException("GraphQL introspection can only be enabled in development.");
        }

        var databaseConfig = configuration
            .GetSection("Database")
            .Get<DatabaseConfig>() ?? new DatabaseConfig();

        if (string.IsNullOrWhiteSpace(databaseConfig.Name))
        {
            throw new InvalidOperationException("Database:Name is required.");
        }

        var rawExportConfig = configuration
            .GetSection("Export")
            .Get<ExportConfig>() ?? new ExportConfig();
        var storageRoot = string.IsNullOrWhiteSpace(rawExportConfig.StorageRoot)
            ? System.IO.Path.Combine(System.IO.Path.GetTempPath(), "graphql-data-service-exports")
            : rawExportConfig.StorageRoot;
        var fullStorageRoot = System.IO.Path.GetFullPath(System.IO.Path.Combine(environment.ContentRootPath, storageRoot));
        var fullContentRoot = System.IO.Path.GetFullPath(environment.ContentRootPath);

        if (!System.IO.Path.GetRelativePath(fullContentRoot, fullStorageRoot).StartsWith("..", StringComparison.Ordinal))
        {
            throw new InvalidOperationException("Export:StorageRoot must be outside the application content directory.");
        }

        if (rawExportConfig.MaxRows is < 1 or > 100_000)
        {
            throw new InvalidOperationException("Export:MaxRows must be between 1 and 100000.");
        }

        if (rawExportConfig.ExpiryMinutes is < 1 or > 1440)
        {
            throw new InvalidOperationException("Export:ExpiryMinutes must be between 1 and 1440.");
        }

        Directory.CreateDirectory(fullStorageRoot);
        var probePath = System.IO.Path.Combine(fullStorageRoot, $".write-test-{Guid.NewGuid():N}");
        File.WriteAllText(probePath, string.Empty);
        File.Delete(probePath);

        var exportConfig = new ExportConfig
        {
            StorageRoot = fullStorageRoot,
            MaxRows = rawExportConfig.MaxRows,
            ExpiryMinutes = rawExportConfig.ExpiryMinutes
        };

        services.AddSingleton(graphqlConfig);
        services.AddSingleton(databaseConfig);
        services.AddSingleton(exportConfig);

        return services;
    }
}
