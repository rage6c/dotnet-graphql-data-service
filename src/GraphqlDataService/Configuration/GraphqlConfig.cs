namespace GraphqlDataService.Configuration;

public sealed class GraphqlConfig
{
    public int MaxExecutionDepth { get; init; } = 12;

    public int MaxPageSize { get; init; } = 100;

    public bool EnableSchemaIntrospection { get; init; }

    public bool EnableGraphqlTooling { get; init; }

    public bool ExportSchema { get; init; } = true;
}
