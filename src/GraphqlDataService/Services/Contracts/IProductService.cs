using GraphqlDataService.GraphQL.Contracts;
using GraphqlDataService.GraphQL.Inputs;

namespace GraphqlDataService.Services.Contracts;

public interface IProductService
{
    Task<Product?> GetByIdOrDefaultAsync(int id, CancellationToken cancellationToken);

    Task<IReadOnlyList<Product>> GetByIdsAsync(
        IReadOnlyCollection<int> ids,
        CancellationToken cancellationToken);

    Task<PagedResult<Product>> GetPagedAsync(
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken);

    Task<Product> CreateAsync(
        CreateProductInput input,
        CancellationToken cancellationToken);
}
