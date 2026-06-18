using GraphqlDataService.Data;
using GraphqlDataService.GraphQL.Contracts;
using GraphqlDataService.GraphQL.DataLoaders;
using GraphqlDataService.Data.Entities;
using GreenDonut;
using Microsoft.EntityFrameworkCore;

namespace GraphqlDataService.Tests;

public sealed class ProductDataLoaderTests
{
    [Fact]
    public async Task LoadPageAsync_ReturnsPagedResult()
    {
        await using var dbContext = CreateDbContext();
        await dbContext.SeedSampleDataAsync();

        var loader = new ProductByIdDataLoader(AutoBatchScheduler.Default, dbContext);
        var result = await loader.LoadPageAsync(
            1,
            2,
            query => query.OrderBy(product => product.Name),
            CancellationToken.None);

        Assert.Equal(1, result.PageNumber);
        Assert.Equal(2, result.PageSize);
        Assert.True(result.TotalCount >= 3);
        Assert.Equal(2, result.Items.Count);
    }

    [Fact]
    public async Task LoadAsync_ReturnsSingleProduct()
    {
        await using var dbContext = CreateDbContext();
        await dbContext.SeedSampleDataAsync();

        var loader = new ProductByIdDataLoader(AutoBatchScheduler.Default, dbContext);
        var product = await loader.LoadAsync(1, CancellationToken.None);

        Assert.NotNull(product);
        Assert.Equal(1, product.Id);
    }

    [Fact]
    public async Task LoadAsync_MultipleKeys_BatchesAndPreservesKeyMapping()
    {
        await using var dbContext = CreateDbContext();
        await dbContext.SeedSampleDataAsync();

        var loader = new ProductByIdDataLoader(AutoBatchScheduler.Default, dbContext);
        var products = await loader.LoadAsync([1, 2, 1, -1], CancellationToken.None);

        Assert.Equal(4, products.Count);
        Assert.Equal(1, products[0]?.Id);
        Assert.Equal(2, products[1]?.Id);
        Assert.Same(products[0], products[2]);
        Assert.Null(products[3]);
    }

    [Fact]
    public void ProductByIdDataLoader_InheritsSharedDataLoaderBase()
    {
        Assert.True(typeof(DataLoader<Product, ProductEntity>)
            .IsAssignableFrom(typeof(ProductByIdDataLoader)));
    }

    private static AppDbContext CreateDbContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new AppDbContext(options);
    }
}
