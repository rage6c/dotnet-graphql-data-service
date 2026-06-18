using GraphqlDataService.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace GraphqlDataService.Data;

public static class SampleDataSeeder
{
    public static async Task SeedSampleDataAsync(this IServiceProvider services)
    {
        await using var scope = services.CreateAsyncScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        await dbContext.SeedSampleDataAsync();
    }

    public static async Task SeedSampleDataAsync(this AppDbContext dbContext)
    {
        await dbContext.Database.EnsureCreatedAsync();

        if (await dbContext.Products.AnyAsync())
        {
            return;
        }

        var hardware = new CategoryEntity { Id = 1, Name = "Hardware" };
        var software = new CategoryEntity { Id = 2, Name = "Software" };

        dbContext.Categories.AddRange(hardware, software);
        dbContext.Products.AddRange(
            new ProductEntity
            {
                Id = 1,
                CategoryId = hardware.Id,
                Name = "GraphQL Gateway",
                Description = "A sample hardware gateway device.",
                UnitPrice = 149.99m,
                StockQuantity = 12,
                CreatedUtc = DateTime.UtcNow.AddDays(-10)
            },
            new ProductEntity
            {
                Id = 2,
                CategoryId = hardware.Id,
                Name = "Telemetry Sensor",
                Description = "A sample telemetry sensor.",
                UnitPrice = 79.50m,
                StockQuantity = 42,
                CreatedUtc = DateTime.UtcNow.AddDays(-4)
            },
            new ProductEntity
            {
                Id = 3,
                CategoryId = software.Id,
                Name = "Analytics License",
                Description = "A sample annual analytics license.",
                UnitPrice = 499.00m,
                StockQuantity = 999,
                CreatedUtc = DateTime.UtcNow.AddDays(-2)
            });

        await dbContext.SaveChangesAsync();
    }
}
