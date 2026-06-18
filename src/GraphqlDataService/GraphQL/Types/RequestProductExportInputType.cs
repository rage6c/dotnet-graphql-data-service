using GraphqlDataService.GraphQL.Inputs;

namespace GraphqlDataService.GraphQL.Types;

public sealed class RequestProductExportInputType : InputObjectType<RequestProductExportInput>
{
    protected override void Configure(IInputObjectTypeDescriptor<RequestProductExportInput> descriptor)
    {
        descriptor.Description("Input required to request a product export.");
        descriptor.Field(input => input.Format)
            .Description("The export file format.");
        descriptor.Field(input => input.CategoryId)
            .Description("Optional category identifier used to filter exported products.");
    }
}
