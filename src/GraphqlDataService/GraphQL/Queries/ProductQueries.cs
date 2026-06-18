using System.ComponentModel.DataAnnotations;
using GraphqlDataService.Configuration;
using GraphqlDataService.GraphQL.Contracts;
using GraphqlDataService.GraphQL.DataLoaders;

namespace GraphqlDataService.GraphQL.Queries;

public sealed class ProductQueries
{
    public Task<Product?> GetProductAsync(
        int id,
        ProductByIdDataLoader productByIdDataLoader,
        CancellationToken cancellationToken) =>
        productByIdDataLoader.LoadAsync(id, cancellationToken);

    public Task<PagedResult<Product>> GetProductsAsync(
        int pageNumber,
        int pageSize,
        GraphqlConfig graphqlConfig,
        ProductByIdDataLoader productByIdDataLoader,
        CancellationToken cancellationToken)
    {
        if (pageSize > graphqlConfig.MaxPageSize)
        {
            throw new ValidationException($"Page size cannot be greater than {graphqlConfig.MaxPageSize}.");
        }

        return productByIdDataLoader.LoadPageAsync(
            pageNumber,
            pageSize,
            query => query.OrderBy(product => product.Name),
            cancellationToken);
    }
}
