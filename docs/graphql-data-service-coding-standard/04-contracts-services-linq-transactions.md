# Contracts, Services, LINQ, And Transactions

## GraphQL Contracts

GraphQL contracts are public API shapes generated from C# code-first types. They must not be EF entities.

```csharp
public sealed record Product(
    int Id,
    string Name,
    string? Description,
    decimal UnitPrice);

public sealed record PagedResult<T>(
    IReadOnlyList<T> Items,
    int PageNumber,
    int PageSize,
    int TotalCount);
```

Contract rules:

- Use output contracts for GraphQL object shapes.
- Use `Input` records for GraphQL input shapes.
- Use `Payload` records for mutation results.
- Use `PagedResult<T>` for paged list results.
- Keep contracts free of business logic.
- Never include sensitive internal fields unless the schema intentionally exposes them.
- Keep persistence-only fields out of GraphQL output contracts.
- Keep C# nullability aligned with the generated schema.

## Service Contracts

Define service contracts in `Services/Contracts`.

```csharp
public interface IProductService
{
    Task<Product?> GetByIdOrDefaultAsync(int id, CancellationToken cancellationToken);
    Task<IReadOnlyList<Product>> GetByIdsAsync(IReadOnlyCollection<int> ids, CancellationToken cancellationToken);
    Task<PagedResult<Product>> GetPagedAsync(int pageNumber, int pageSize, CancellationToken cancellationToken);
    Task<Product> CreateAsync(CreateProductInput input, CancellationToken cancellationToken);
    Task<Product> UpdateAsync(int id, UpdateProductInput input, CancellationToken cancellationToken);
    Task DeleteAsync(int id, CancellationToken cancellationToken);
}
```

Service contract rules:

- Return GraphQL/API contracts, not EF entities.
- Return `PagedResult<T>` for paged list operations.
- Use `Task` and async methods for I/O work.
- Keep contracts focused on use cases, not database operations.
- Avoid leaking EF-specific types from service interfaces.
- Accept `CancellationToken` on all I/O methods.

## Business Services

Services contain business logic, validation that needs data access, transactional workflows, data access orchestration, and mapping.

```csharp
public sealed class ProductService(AppDbContext dbContext) : IProductService
{
    public async Task<Product?> GetByIdOrDefaultAsync(
        int id,
        CancellationToken cancellationToken)
    {
        return await dbContext.Products
            .AsNoTracking()
            .Where(product => product.Id == id)
            .Select(product => new Product(
                product.Id,
                product.Name,
                product.Description,
                product.UnitPrice))
            .FirstOrDefaultAsync(cancellationToken);
    }
}
```

Service rules:

- Put business rules in services, not resolvers.
- Use `AsNoTracking()` for every EF-backed GraphQL query path.
- Throw custom application exceptions for expected failures in mutation workflows.
- Return `null` only when the schema intentionally models a missing object as nullable.
- Keep mapping close to the service unless mapping becomes large enough to justify a mapper.
- Avoid returning `IQueryable` outside the service. A framework-provided filtering/projection layer documented in the project README is the only exception.
- Prefer one service method per use case.

## LINQ Expressions

Keep LINQ execution in the layer that owns the data source. Build expressions deliberately and call terminal operations only at the correct boundary.

LINQ rules:

- Use EF LINQ only in the data or service layer.
- Keep `Where`, `OrderBy`, `Skip`, `Take`, and `Select` before terminal operations.
- Prefer projecting to GraphQL contracts before materializing.
- Use async EF terminal operations such as `ToListAsync`, `FirstOrDefaultAsync`, `SingleOrDefaultAsync`, `AnyAsync`, and `CountAsync`.
- Pass `CancellationToken` to EF terminal operations.
- Use `AsNoTracking()` for every EF-backed GraphQL query path before filtering, projection, and materialization.
- Do not call `ToList`, `AsEnumerable`, or `ToArray` early just to continue filtering in memory.
- Do not use local C# methods inside EF expressions unless they are known to translate to SQL.
- Use `Include` only when returning entity graphs is required. Prefer `Select` projections for API contracts.

## WHERE IN For Data Loaders

Use `Contains` over a bounded, materialized scalar collection when a data loader needs SQL `WHERE ... IN (...)`.

```csharp
var productIds = keys
    .Where(id => id > 0)
    .Distinct()
    .ToArray();

var products = await dbContext.Products
    .AsNoTracking()
    .Where(product => productIds.Contains(product.Id))
    .Select(product => new Product(
        product.Id,
        product.Name,
        product.Description,
        product.UnitPrice))
    .ToListAsync(cancellationToken);
```

Data loader query rules:

- Use `ids.Contains(entity.Id)` for scalar ID or code lookups.
- Use `AsNoTracking()` on every EF query used by data loaders.
- Materialize, normalize, validate, and de-duplicate lookup values before building the EF query.
- Return an empty result before querying when the lookup list is empty.
- Keep lookup lists bounded.
- Do not use entity objects in `Contains`; use scalar keys such as `int`, `Guid`, or `string`.
- Return results in a shape that can be mapped back to every requested key.

## Transactions

Use transactions for multi-step consistency.

Transaction rules:

- Wrap multi-entity or multi-table writes in a transaction.
- Keep transaction boundaries in services.
- Do not begin transactions in resolvers.
- Keep transactions short.
- Commit only after all validation and persistence steps succeed.
- Roll back on expected and unexpected failures.
