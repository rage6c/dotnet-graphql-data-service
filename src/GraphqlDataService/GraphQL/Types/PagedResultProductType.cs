using GraphqlDataService.GraphQL.Contracts;

namespace GraphqlDataService.GraphQL.Types;

public sealed class PagedResultProductType : ObjectType<PagedResult<Product>>
{
    protected override void Configure(IObjectTypeDescriptor<PagedResult<Product>> descriptor)
    {
        descriptor.Name("PagedResultOfProduct");
        descriptor.Description("A one-based page of products with total count metadata.");
        descriptor.Field(result => result.Items)
            .Description("The products in the requested page.");
        descriptor.Field(result => result.PageNumber)
            .Description("The one-based page number returned.");
        descriptor.Field(result => result.PageSize)
            .Description("The requested number of products per page.");
        descriptor.Field(result => result.TotalCount)
            .Description("The total number of products available before paging.");
    }
}
