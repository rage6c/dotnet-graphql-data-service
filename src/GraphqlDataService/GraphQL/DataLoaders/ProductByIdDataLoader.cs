using GraphqlDataService.Data;
using GraphqlDataService.Data.Entities;
using GraphqlDataService.GraphQL.Contracts;
using GreenDonut;

namespace GraphqlDataService.GraphQL.DataLoaders;

public sealed class ProductByIdDataLoader(
    IBatchScheduler batchScheduler,
    AppDbContext dbContext)
    : DataLoader<Product, ProductEntity>(batchScheduler, dbContext)
{
    protected override IQueryable<KeyValuePair<int, Product>> ProjectBatch(
        IQueryable<ProductEntity> query,
        int[] keys) =>
        query
            .Where(product => keys.Contains(product.Id))
            .Select(product => new KeyValuePair<int, Product>(
                product.Id,
                new Product(
                    product.Id,
                    product.CategoryId,
                    product.Name,
                    product.Description,
                    product.UnitPrice,
                    product.StockQuantity,
                    product.CreatedUtc)));

    protected override IQueryable<Product> ProjectPage(IQueryable<ProductEntity> query) =>
        query
            .OrderBy(product => product.Name)
            .Select(product => new Product(
                product.Id,
                product.CategoryId,
                product.Name,
                product.Description,
                product.UnitPrice,
                product.StockQuantity,
                product.CreatedUtc));
}
