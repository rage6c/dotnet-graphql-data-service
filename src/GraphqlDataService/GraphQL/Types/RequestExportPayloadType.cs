using GraphqlDataService.GraphQL.Payloads;

namespace GraphqlDataService.GraphQL.Types;

public sealed class RequestExportPayloadType : ObjectType<RequestExportPayload>
{
    protected override void Configure(IObjectTypeDescriptor<RequestExportPayload> descriptor)
    {
        descriptor.Description("Metadata returned after an export is requested.");
        descriptor.Field(payload => payload.ExportId)
            .Description("Opaque identifier for the generated export.");
        descriptor.Field(payload => payload.Status)
            .Description("The export status.");
        descriptor.Field(payload => payload.DownloadUrl)
            .Description("The same-service download URL when the export is ready.");
        descriptor.Field(payload => payload.ExpiresUtc)
            .Description("The UTC timestamp when the export expires.");
    }
}
