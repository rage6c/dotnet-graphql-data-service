using GraphqlDataService.Configuration;
using GraphqlDataService.GraphQL.DataLoaders;
using GraphqlDataService.GraphQL.Errors;
using GraphqlDataService.GraphQL.Mutations;
using GraphqlDataService.GraphQL.Queries;
using GraphqlDataService.GraphQL.Types;
using HotChocolate.Execution;

namespace GraphqlDataService.Extensions;

public static class GraphqlExtensions
{
    public static IServiceCollection AddGraphqlDataService(
        this IServiceCollection services,
        IHostEnvironment environment)
    {
        services.AddDataLoader<ProductByIdDataLoader>();
        services.AddDataLoader<CategoryByIdDataLoader>();

        services
            .AddGraphQLServer()
            .AddQueryType<ProductQueries>()
            .AddType<ProductQueriesType>()
            .AddMutationType<ProductMutations>()
            .AddType<ProductMutationsType>()
            .AddType<ProductType>()
            .AddType<CategoryType>()
            .AddType<CreateProductInputType>()
            .AddType<CreateProductPayloadType>()
            .AddType<RequestProductExportInputType>()
            .AddType<RequestExportPayloadType>()
            .AddType<ExportFormatType>()
            .AddType<PagedResultProductType>()
            .AddErrorFilter<GraphqlErrorFilter>()
            .DisableIntrospection(!environment.IsDevelopment())
            .ModifyRequestOptions(options =>
            {
                options.IncludeExceptionDetails = environment.IsDevelopment();
            });

        return services;
    }

    public static async Task ExportGraphqlSchemaAsync(
        this WebApplication app,
        string schemaPath)
    {
        var config = app.Services.GetRequiredService<GraphqlConfig>();

        if (!config.ExportSchema)
        {
            return;
        }

        var executor = await app.Services.GetRequestExecutorAsync();
        var schema = executor.Schema.ToString();
        var path = System.IO.Path.IsPathRooted(schemaPath)
            ? schemaPath
            : System.IO.Path.Combine(app.Environment.ContentRootPath, schemaPath);

        await File.WriteAllTextAsync(path, schema);
    }
}
