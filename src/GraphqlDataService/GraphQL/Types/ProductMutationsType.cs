using GraphqlDataService.GraphQL.Mutations;

namespace GraphqlDataService.GraphQL.Types;

public sealed class ProductMutationsType : ObjectType<ProductMutations>
{
    protected override void Configure(IObjectTypeDescriptor<ProductMutations> descriptor)
    {
        descriptor.Description("Product catalog commands.");

        descriptor
            .Field(mutation => mutation.CreateProductAsync(default!, default!, default))
            .Name("createProduct")
            .Description("Creates a product and returns the created product. This mutation is not idempotent.")
            .Argument("input", argument => argument.Description("The product creation input."));

        descriptor
            .Field(mutation => mutation.RequestProductExportAsync(default!, default!, default))
            .Name("requestProductExport")
            .Description("Creates a product export and returns download metadata. This mutation is not idempotent.")
            .Argument("input", argument => argument.Description("The product export request input."));
    }
}
