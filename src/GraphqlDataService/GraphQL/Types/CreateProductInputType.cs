using GraphqlDataService.GraphQL.Inputs;

namespace GraphqlDataService.GraphQL.Types;

public sealed class CreateProductInputType : InputObjectType<CreateProductInput>
{
    protected override void Configure(IInputObjectTypeDescriptor<CreateProductInput> descriptor)
    {
        descriptor.Description("Input required to create a product.");
        descriptor.Field(input => input.CategoryId)
            .Description("The category identifier for the new product.");
        descriptor.Field(input => input.Name)
            .Description("The product display name.");
        descriptor.Field(input => input.Description)
            .Description("Optional product details for client display.");
        descriptor.Field(input => input.UnitPrice)
            .Description("The product unit price in the configured catalog currency.");
        descriptor.Field(input => input.StockQuantity)
            .Description("The initial available stock quantity.");
    }
}
