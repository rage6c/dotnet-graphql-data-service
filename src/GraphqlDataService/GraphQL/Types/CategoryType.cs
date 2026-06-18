using GraphqlDataService.GraphQL.Contracts;

namespace GraphqlDataService.GraphQL.Types;

public sealed class CategoryType : ObjectType<Category>
{
    protected override void Configure(IObjectTypeDescriptor<Category> descriptor)
    {
        descriptor.Description("A category that groups products.");
        descriptor.Field(category => category.Id)
            .Description("The stable category identifier.")
            .Type<NonNullType<IntType>>();
        descriptor.Field(category => category.Name)
            .Description("The category display name.")
            .Type<NonNullType<StringType>>();
    }
}
