# Dependency Injection

## Resolver Dependencies

Resolvers should receive dependencies through method parameters or constructor injection according to the GraphQL framework pattern used by the project.

Resolver DI rules:

- Inject services, data loaders, loggers, and lightweight collaborators.
- Do not inject `IServiceProvider` into resolvers except at composition boundaries.
- Do not inject raw `IConfiguration` into resolvers.
- Do not inject `DbContext` into high-level root resolvers when a service abstraction exists.
- Do not create service instances manually.
- Keep resolver classes stateless.

## Scoped vs Transient vs Singleton

Use lifetimes deliberately.

Lifetime rules:

- Register EF `DbContext` with the standard scoped lifetime unless the framework integration requires a factory.
- Register business services as scoped when they depend on scoped data access.
- Register stateless utility services as singleton only when all dependencies are singleton-safe.
- Register data loaders using the GraphQL framework's data loader registration pattern.
- Do not inject scoped services into singletons.

## Data Loaders

Data loaders batch and cache single-entity and related lookups within a GraphQL request.

Use the shared abstract base for single-entity lookups:

```csharp
public abstract class DataLoader<T, E>(
    IBatchScheduler batchScheduler,
    AppDbContext dbContext)
    : BatchDataLoader<int, T>(batchScheduler, new DataLoaderOptions())
    where T : class
    where E : class
{
    protected abstract IQueryable<KeyValuePair<int, T>> ProjectBatch(
        IQueryable<E> query,
        int[] keys);

    protected abstract IQueryable<T> ProjectPage(IQueryable<E> query);

    protected override async Task<IReadOnlyDictionary<int, T>> LoadBatchAsync(
        IReadOnlyList<int> keys,
        CancellationToken cancellationToken)
    {
        var normalizedKeys = keys
            .Where(key => key > 0)
            .Distinct()
            .ToArray();

        if (normalizedKeys.Length == 0)
        {
            return new Dictionary<int, T>();
        }

        var query = dbContext.Set<E>().AsNoTracking();

        return await ProjectBatch(query, normalizedKeys)
            .ToDictionaryAsync(item => item.Key, item => item.Value, cancellationToken);
    }

    public async Task<PagedResult<T>> LoadPageAsync(
        int pageNumber,
        int pageSize,
        Func<IQueryable<E>, IOrderedQueryable<E>> sortExpression,
        CancellationToken cancellationToken)
    {
        if (pageNumber < 1)
        {
            throw new ValidationException("Page number must be greater than zero.");
        }

        if (pageSize < 1)
        {
            throw new ValidationException("Page size must be greater than zero.");
        }

        var query = ProjectPage(sortExpression(dbContext.Set<E>().AsNoTracking()));
        var totalCount = await query.CountAsync(cancellationToken);
        var items = await query
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return new PagedResult<T>(items, pageNumber, pageSize, totalCount);
    }
}
```

The example shows the standard shape. Implementations may adjust projection hooks or framework base classes, but must preserve the same generic intent: `T` is the GraphQL query type returned by resolvers, `E` is the EF entity type queried from the database, and paged loads return `PagedResult<T>`. Sort expressions operate on `IQueryable<E>` so the `ORDER BY` clause translates to SQL on entity columns.

Data loader rules:

- Use data loaders for every single-entity resolver lookup by ID, foreign key, code, or other bounded key.
- Single-entity data loaders must inherit from `DataLoader<T, E>`.
- `DataLoader<T, E>` must provide a `LoadPageAsync(...)` path that returns `PagedResult<T>`.
- `LoadPageAsync` requires a `Func<IQueryable<E>, IOrderedQueryable<E>> sortExpression` parameter for stable SQL `ORDER BY` before paging.
- `ProjectPage` handles projection only; sorting is the caller's responsibility through the sort expression.
- Do not query `DbContext` directly from resolvers for single-entity lookups.
- Keep `AsNoTracking()` in the abstract base query path and in any custom data loader query path.
- Keep data loader cache request-scoped.
- Return predictable results for missing keys.
- Preserve key-to-result mapping.
- Do not use data loaders as cross-request caches.
- Do not put business workflows in data loaders.

## Convention-Based Registration

Use extension methods to keep `Program.cs` readable.

```csharp
public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddProductServices(this IServiceCollection services)
    {
        services.AddScoped<IProductService, ProductService>();
        return services;
    }
}
```

Registration rules:

- Group related registrations in extension methods.
- Register Hot Chocolate/GreenDonut data loaders with `services.AddDataLoader<ProductByIdDataLoader>()`.
- Register services against interfaces when an interface exists.
- Use Scrutor only for clear conventions and only where it improves maintainability.
- Keep registration errors visible at startup.
- Avoid hidden reflection registration for security-sensitive components.
