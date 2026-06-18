using GraphqlDataService.Configuration;
using GraphqlDataService.Data;
using Microsoft.EntityFrameworkCore;

namespace GraphqlDataService.Extensions;

public static class DatabaseExtensions
{
    public static IServiceCollection AddDatabase(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var databaseConfig = configuration
            .GetSection("Database")
            .Get<DatabaseConfig>() ?? new DatabaseConfig();

        services.AddDbContext<AppDbContext>(options =>
            options.UseInMemoryDatabase(databaseConfig.Name));

        return services;
    }
}
