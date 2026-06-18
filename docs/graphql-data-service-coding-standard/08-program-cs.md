# Program.cs

## Responsibilities

`Program.cs` is the composition root. It wires configuration, services, GraphQL server components, middleware, logging, health checks, and hosted services.

Program rules:

- Keep `Program.cs` readable and mostly declarative.
- Move related registration blocks into extension methods.
- Validate configuration at startup.
- Register GraphQL query, mutation, subscription, type, input, payload, data loader, error filter, and instrumentation components in one predictable place.
- Generate `schema.graphql` from the executable schema in `Program.cs` when the configured schema export flag is enabled.
- Do not place business logic in `Program.cs`.

## Recommended Shape

```csharp
var builder = WebApplication.CreateBuilder(args);

builder.Host.UseSerilog((context, services, loggerConfiguration) =>
{
    loggerConfiguration.ReadFrom.Configuration(context.Configuration);
});

builder.Services
    .AddValidatedConfiguration(builder.Configuration)
    .AddDatabase(builder.Configuration)
    .AddProductServices()
    .AddGraphqlDataService()
    .AddServiceHealthChecks();

var app = builder.Build();

app.UseSerilogRequestLogging();

app.MapHealthChecks("/health/live");
app.MapHealthChecks("/health/ready");
app.MapGraphQL("/graphql");

if (app.Configuration.GetValue<bool>("Graphql:ExportSchema"))
    await app.ExportGraphqlSchemaAsync("schema.graphql");

app.Run();
```

`ExportGraphqlSchemaAsync` should be implemented as a small application extension that resolves the executable schema, prints it, and writes it to the configured path only when schema export is enabled for local development, CI, or an explicit schema generation command.

## Code-First GraphQL Registration

GraphQL registration rules:

- Register root query, mutation, and subscription types explicitly.
- Register object types, input types, payload types, data loaders, and error filters explicitly or through a clear convention.
- Generate `schema.graphql` from the registered executable schema.
- Configure request limits, paging defaults, and complexity/depth limits.
- Enable GraphQL introspection queries only when `app.Environment.IsDevelopment()`.
- Disable development-only tools outside approved environments.
- Add instrumentation and error filtering consistently.
- Keep schema registration and schema export covered by tests.

## Middleware Ordering

Middleware ordering rules:

- Register request logging early.
- Register routing before endpoint mapping when required by the hosting model.
- Register authentication/authorization middleware only when a future standard introduces access control, and document any upstream access-control boundary in the project README.
- Map health checks separately from GraphQL.
- Map GraphQL at a stable path such as `/graphql`.
- If optional server-side exports are implemented, map download endpoints separately from GraphQL and follow [16-export-downloads.md](16-export-downloads.md).
- Restrict GraphQL IDE/tooling endpoints to development or approved internal environments.

## Database Startup Rules

Database rules:

- Do not run destructive migrations automatically at startup.
- Run production migrations through controlled deployment automation.
- Fail fast when required database configuration is missing.
- Use readiness checks for database connectivity.
