using GraphqlDataService.GraphQL.Queries;

namespace GraphqlDataService.GraphQL.Types;

public sealed class ProductQueriesType : ObjectType<ProductQueries>
{
    protected override void Configure(IObjectTypeDescriptor<ProductQueries> descriptor)
    {
        descriptor.Description("Read-only product catalog queries.");

        descriptor
            .Field(query => query.GetProductAsync(default, default!, default))
            .Name("product")
            .Description("Gets one product by its stable identifier.")
            .Argument("id", argument => argument.Description("The product identifier."));

        descriptor
            .Field(query => query.GetProductsAsync(default, default, default!, default!, default))
            .Name("products")
            .Description("Gets a one-based page of products ordered by name.")
            .Argument("pageNumber", argument => argument.Description("The one-based page number."))
            .Argument("pageSize", argument => argument.Description("The number of products to return in the page."));
    }
}
