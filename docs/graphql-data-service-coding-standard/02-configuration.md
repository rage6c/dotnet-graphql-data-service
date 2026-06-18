# Configuration

## Configuration Object Pattern

Load configuration into strongly typed objects. Do not pass raw `IConfiguration` through services or resolvers.

```csharp
public sealed class GraphqlConfig
{
    public int MaxExecutionDepth { get; init; } = 12;
    public int MaxPageSize { get; init; } = 100;
    public bool EnableSchemaIntrospection { get; init; }
    public bool EnableGraphqlTooling { get; init; }
}
```

Configuration rules:

- Use one config object per concern.
- Validate required values during startup.
- Register validated config objects as singletons.
- Do not read environment variables directly outside startup/configuration code.
- Do not commit secrets in `appsettings*.json`.
- Keep environment-specific values in environment-specific configuration sources.

## appsettings Example

```json
{
  "Graphql": {
    "MaxExecutionDepth": 12,
    "MaxPageSize": 100,
    "EnableSchemaIntrospection": false,
    "EnableGraphqlTooling": false
  },
  "Database": {
    "ConnectionString": ""
  }
}
```

Development override:

```json
{
  "Graphql": {
    "EnableSchemaIntrospection": true,
    "EnableGraphqlTooling": true
  }
}
```

## Options Pattern

Use the options pattern only at the composition boundary. Application services should depend on validated config objects, not `IOptions<T>`, unless dynamic reload is a deliberate requirement.

```csharp
builder.Services
    .AddOptions<GraphqlConfig>()
    .Bind(builder.Configuration.GetSection("Graphql"))
    .Validate(config => config.MaxPageSize is > 0 and <= 500)
    .ValidateOnStart();
```

## Review Checklist

- Typed config object exists for each configuration area.
- Startup validation fails fast for missing or invalid values.
- Resolvers and services do not depend on raw `IConfiguration`.
- GraphQL introspection queries are enabled only in development.
- GraphQL development tooling is enabled only in development.
- Secrets are not committed.
