# Review Checklist Examples

## GraphQL Schema And Resolvers

### Code-first schema generates schema.graphql

Good:

```csharp
public sealed class ProductType : ObjectType<Product>
{
    protected override void Configure(IObjectTypeDescriptor<Product> descriptor)
    {
        descriptor.Description("A product available through the catalog.");
        descriptor.Field(product => product.Id).Type<NonNullType<IdType>>();
        descriptor.Field(product => product.Name).Type<NonNullType<StringType>>();
    }
}
```

Bad:

```csharp
public sealed class ProductType : ObjectType<ProductEntity>
{
}
```

Check:

- Public schema changes are made through code-first GraphQL types, inputs, payloads, and resolvers.
- `schema.graphql` is generated from `Program.cs` and committed with schema-affecting changes.
- EF entities do not generate or define the public schema.

### Resolvers are thin

Good:

```csharp
public Task<Product?> GetProductAsync(
    int id,
    IProductService productService,
    CancellationToken cancellationToken) =>
    productService.GetByIdOrDefaultAsync(id, cancellationToken);
```

Bad:

```csharp
public async Task<Product?> GetProductAsync(int id, AppDbContext dbContext)
{
    var entity = await dbContext.Products.FindAsync(id);
    entity.LastViewedUtc = DateTime.UtcNow;
    await dbContext.SaveChangesAsync();
    return new Product(entity.Id, entity.Name, entity.Description, entity.UnitPrice);
}
```

Check:

- Query resolvers do not mutate state.
- Resolvers delegate business rules to services.
- Resolvers propagate cancellation tokens.
- EF-backed query paths called by resolvers use `AsNoTracking()`.

### Data loaders avoid N+1 queries

Good:

```csharp
public sealed class CustomerByIdDataLoader(
    IBatchScheduler batchScheduler,
    AppDbContext dbContext)
    : DataLoader<Customer, CustomerEntity>(batchScheduler, dbContext)
{
    protected override IQueryable<KeyValuePair<int, Customer>> ProjectBatch(
        IQueryable<CustomerEntity> query,
        int[] keys) =>
        query
            .Where(customer => keys.Contains(customer.Id))
            .Select(customer => new KeyValuePair<int, Customer>(
                customer.Id,
                new Customer(customer.Id, customer.Name)));

    protected override IQueryable<Customer> ProjectPage(
        IQueryable<CustomerEntity> query) =>
        query.Select(customer => new Customer(customer.Id, customer.Name));
}

public Task<Customer?> GetCustomerAsync(
    [Parent] Order order,
    CustomerByIdDataLoader dataLoader,
    CancellationToken cancellationToken) =>
    dataLoader.LoadAsync(order.CustomerId, cancellationToken);

public Task<PagedResult<Product>> GetProductsAsync(
    int pageNumber,
    int pageSize,
    ProductByIdDataLoader productByIdDataLoader,
    CancellationToken cancellationToken) =>
    productByIdDataLoader.LoadPageAsync(
        pageNumber, pageSize,
        query => query.OrderBy(product => product.Name),
        cancellationToken);
```

Bad:

```csharp
public Task<Customer?> GetCustomerAsync([Parent] Order order, AppDbContext dbContext) =>
    dbContext.Customers.FirstOrDefaultAsync(customer => customer.Id == order.CustomerId);
```

Check:

- Child fields use data loaders for related lookups.
- Single-entity lookups use data loaders derived from `DataLoader<T, E>`.
- Data-loader-backed paged fields use `DataLoader<T, E>.LoadPageAsync(...)` with a required sort expression.
- Resolvers do not query `DbContext` directly for single-entity lookups.
- Data loader EF queries use `AsNoTracking()`.
- Batch queries de-duplicate keys.
- Missing keys are handled consistently.
- Sort expressions operate on `IQueryable<E>` to produce SQL-level `ORDER BY` on entity columns.

## Contracts And Services

### GraphQL contracts are separate from EF entities

Good:

```csharp
public sealed record Product(int Id, string Name, string? Description, decimal UnitPrice);
```

Bad:

```csharp
public DbSet<ProductEntity> Products => Set<ProductEntity>();
```

Check:

- GraphQL object types do not expose EF entities by accident.
- Input and payload types are purpose-specific.
- Sensitive fields are not included in public contracts.

### Business rules are in services

Good:

```csharp
public Task<Product> CreateProductAsync(
    CreateProductInput input,
    CancellationToken cancellationToken) =>
    productService.CreateAsync(input, cancellationToken);
```

Bad:

```csharp
public async Task<Product> CreateProductAsync(CreateProductInput input)
{
    if (input.UnitPrice <= 0)
    {
        throw new Exception("Invalid price");
    }

    // Persistence and mapping hidden in resolver.
}
```

Check:

- Validation that needs data access is in services.
- Mutations use transactions for multi-step writes.
- Services return GraphQL/API contracts, not EF entities.

## EF Core

### EF mapping uses Fluent API with explicit schemas

Good:

```csharp
modelBuilder.HasDefaultSchema(DatabaseSchemas.Catalog);
modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
```

Bad:

```csharp
[Table("Products")]
public sealed class ProductEntity
{
    [Key]
    public int Id { get; set; }
}
```

Check:

- Every `DbContext` has `HasDefaultSchema(...)`.
- Every mapped entity has `ToTable("TableName", schemaName)`.
- Entity classes do not use EF mapping annotations.

## Errors And Validation

### GraphQL errors use stable codes

Good:

```csharp
return error
    .WithMessage("Product was not found.")
    .WithCode("NOT_FOUND");
```

Bad:

```csharp
return error.WithMessage(exception.ToString());
```

Check:

- Expected exceptions map to stable extension codes.
- Unexpected exceptions are logged and hidden from clients.
- Validation rejects invalid inputs before persistence.

## Performance

### Pagination is bounded

Good:

```csharp
public Task<PagedResult<Product>> GetProductsAsync(
    int pageNumber,
    int pageSize,
    IProductService productService,
    CancellationToken cancellationToken) =>
    productService.GetPagedAsync(pageNumber, pageSize, cancellationToken);
```

Bad:

```csharp
public Task<List<Product>> GetProductsAsync(AppDbContext dbContext) =>
    dbContext.Products.ToListAsync();
```

Check:

- Unbounded collections require pagination.
- Paged list fields return `PagedResult<T>`.
- Paged results include `pageNumber`, `pageSize`, and `totalCount`.
- Data-loader-backed paged fields use `DataLoader<T, E>.LoadPageAsync(...)`.
- Maximum page size is enforced.
- Expensive fields have depth, complexity, or operation tests.

## Logging And Observability

### Structured placeholders are used

Good:

```csharp
logger.LogInformation(
    "GraphQL operation {OperationName} completed in {ElapsedMilliseconds} ms",
    operationName,
    elapsedMilliseconds);
```

Bad:

```csharp
logger.LogInformation($"GraphQL query {queryText} returned {responseJson}");
```

Check:

- Logs use structured placeholders.
- Variables, response payloads, secrets, and personal data are not logged.
- Operation name and correlation ID are captured when available.

## Testing

### Schema changes are tested

Check:

- Schema builds from code-first registration in tests.
- Important fields, inputs, payloads, descriptions, and deprecations are verified in the generated schema.
- Generated executable schema matches committed `schema.graphql`.
- Resolver tests mock services and data loaders.
- Operation tests assert data shape and error codes.
- Package vulnerability checks pass.

## Optional Exports

### Server-side exports return metadata and use safe downloads

Good:

```csharp
public async Task<RequestExportPayload> RequestProductExportAsync(
    RequestProductExportInput input,
    IProductExportService exportService,
    CancellationToken cancellationToken) =>
    await exportService.RequestAsync(input, cancellationToken);

app.MapGet("/exports/{exportId}/download", async (
    string exportId,
    IExportDownloadService downloadService,
    CancellationToken cancellationToken) =>
{
    var download = await downloadService.GetDownloadAsync(exportId, cancellationToken);
    return download is null
        ? Results.NotFound()
        : Results.File(download.Stream, download.ContentType, download.FileName);
});
```

Bad:

```csharp
app.MapGet("/exports/{fileName}", (string fileName, ExportConfig config) =>
{
    var path = Path.Combine(config.StorageRoot, fileName);
    return Results.File(path);
});
```

Check:

- GraphQL returns export metadata, not Excel or CSV bytes.
- Download endpoints are separate from GraphQL.
- Route IDs are opaque and resolved through trusted export metadata.
- Route values are never used directly as file names or paths.
- Caller access, expiry, and ownership checks happen before streaming files.
- Export queries enforce maximum row count and use `AsNoTracking()`.
- Generated files are stored outside the app content directory or in object storage.
- Cleanup removes expired exports.

## Summary Checklist

- Resolvers are thin and cancellation-aware.
- GraphQL contracts are separate from EF entities.
- Data loaders prevent N+1 queries, including single-entity lookups through `DataLoader<T, E>`.
- `DataLoader<T, E>` provides paged results through `PagedResult<T>`. `LoadPageAsync` accepts a required sort expression on `IQueryable<E>`.
- Every EF-backed GraphQL query path uses `AsNoTracking()`.
- Unbounded collections are paginated.
- Business rules and transactions live in services.
- EF mapping uses Fluent API with explicit schemas.
- GraphQL errors use stable codes and safe messages.
- Configuration is typed and validated at startup.
- Logs are structured and do not contain sensitive payloads.
- Schema evolution uses additive changes and deprecation.
- Tests cover schema, resolvers, services, data loaders, errors, and pagination.
- Optional server-side exports return metadata through GraphQL and use safe same-service or object-storage download URLs.
- Package checks show no unapproved high or critical vulnerabilities.
