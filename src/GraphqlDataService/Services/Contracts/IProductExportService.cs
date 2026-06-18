using GraphqlDataService.GraphQL.Inputs;
using GraphqlDataService.GraphQL.Payloads;

namespace GraphqlDataService.Services.Contracts;

public interface IProductExportService
{
    Task<RequestExportPayload> RequestAsync(
        RequestProductExportInput input,
        CancellationToken cancellationToken);
}
