using GraphqlDataService.GraphQL.Contracts;
using GraphqlDataService.GraphQL.DataLoaders;

namespace GraphqlDataService.GraphQL.Types;

public sealed class ProductType : ObjectType<Product>
{
    protected override void Configure(IObjectTypeDescriptor<Product> descriptor)
    {
        descriptor.Description("A product exposed by the sample GraphQL data service.");
        descriptor.Field(product => product.Id)
            .Description("The stable product identifier.")
            .Type<NonNullType<IntType>>();
        descriptor.Field(product => product.CategoryId).Ignore();
        descriptor.Field(product => product.Name)
            .Description("The product display name.")
            .Type<NonNullType<StringType>>();
        descriptor.Field(product => product.Description)
            .Description("Optional product details for client display.")
            .Type<StringType>();
        descriptor.Field(product => product.UnitPrice)
            .Description("The product unit price in the configured catalog currency.")
            .Type<NonNullType<DecimalType>>();
        descriptor.Field(product => product.StockQuantity)
            .Description("The available stock quantity.")
            .Type<NonNullType<IntType>>();
        descriptor.Field(product => product.CreatedUtc)
            .Description("The UTC timestamp when the product was created.")
            .Type<NonNullType<DateTimeType>>();

        descriptor
            .Field("category")
            .Description("The category that contains this product.")
            .Type<CategoryType>()
            .ResolveWith<ProductResolvers>(resolver =>
                resolver.GetCategoryAsync(default!, default!, default));
    }
}

public sealed class ProductResolvers
{
    public Task<Category?> GetCategoryAsync(
        [Parent] Product product,
        CategoryByIdDataLoader categoryByIdDataLoader,
        CancellationToken cancellationToken) =>
        categoryByIdDataLoader.LoadAsync(product.CategoryId, cancellationToken);
}
