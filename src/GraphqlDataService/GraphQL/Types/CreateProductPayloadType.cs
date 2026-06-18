using GraphqlDataService.GraphQL.Payloads;

namespace GraphqlDataService.GraphQL.Types;

public sealed class CreateProductPayloadType : ObjectType<CreateProductPayload>
{
    protected override void Configure(IObjectTypeDescriptor<CreateProductPayload> descriptor)
    {
        descriptor.Description("Payload returned after a product is created.");
        descriptor.Field(payload => payload.Product)
            .Description("The created product.");
    }
}
