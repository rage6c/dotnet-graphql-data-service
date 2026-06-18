using GraphqlDataService.GraphQL.Inputs;
using GraphqlDataService.GraphQL.Payloads;
using GraphqlDataService.Services.Contracts;

namespace GraphqlDataService.GraphQL.Mutations;

public sealed class ProductMutations
{
    public async Task<CreateProductPayload> CreateProductAsync(
        CreateProductInput input,
        IProductService productService,
        CancellationToken cancellationToken)
    {
        var product = await productService.CreateAsync(input, cancellationToken);
        return new CreateProductPayload(product);
    }

    public async Task<RequestExportPayload> RequestProductExportAsync(
        RequestProductExportInput input,
        IProductExportService productExportService,
        CancellationToken cancellationToken) =>
        await productExportService.RequestAsync(input, cancellationToken);
}
