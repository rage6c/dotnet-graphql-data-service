# Async, Performance, And Pagination

## Async Method Signatures

Use async for I/O-bound work.

```csharp
public Task<Product?> GetByIdOrDefaultAsync(
    int id,
    CancellationToken cancellationToken);
```

Async rules:

- Use `Task` or `Task<T>` for asynchronous service and resolver methods.
- Add the `Async` suffix to async methods.
- Accept `CancellationToken cancellationToken` as the final parameter.
- Pass cancellation tokens to EF, HTTP, and other async APIs.
- Do not block on async work with `.Result`, `.Wait()`, or `.GetAwaiter().GetResult()`.
- Do not use `async void` except for event handlers.

## Pagination

Use `PagedResult<T>` for paged collections.

The public contract record is defined in [04-contracts-services-linq-transactions.md](04-contracts-services-linq-transactions.md).

Pagination rules:

- Require paging for fields that can return unbounded results.
- Use `PagedResult<T>` for public GraphQL paged collections.
- Use `DataLoader<T, E>.LoadPageAsync(...)` when the paged field is backed by a data loader. Pass a sort expression as the required sort parameter.
- Apply a default page size and reject page sizes above `GraphqlConfig.MaxPageSize` before calling EF-backed query or data-loader paths.
- Include `pageNumber`, `pageSize`, and `totalCount` in every paged result.
- Keep sort order stable so pages remain deterministic.
- Compute `totalCount` with an optimized `CountAsync` on the filtered query.
- Validate `pageNumber` and `pageSize` before querying.
- Use one-based page numbers.

## Complexity And Depth Controls

GraphQL requests can be expensive even when a single HTTP request looks small.

Complexity rules:

- Configure maximum execution depth.
- Configure maximum page size.
- Configure complexity or cost analysis when the framework supports it.
- Reject overly deep, broad, or expensive operations.
- Monitor operation duration, resolver duration, and database query counts.
- Use persisted operations for high-traffic clients when the platform supports them.

## Data Loader Performance

Data loader rules:

- Use the abstract `DataLoader<T, E>` base for single-entity lookups.
- Use `DataLoader<T, E>` for paged entity lists that return `PagedResult<T>`. Pass a sort expression as the required sort parameter to `LoadPageAsync`.
- Use `AsNoTracking()` for every EF-backed data loader query.
- Validate `pageSize` against `GraphqlConfig.MaxPageSize` before invoking `LoadPageAsync(...)`.
- Use one batched database query per key set where practical.
- Keep batch inputs bounded and de-duplicated.
- Return missing keys without throwing unless missing data is an error for that field.
- Avoid per-key database calls.
- Do not use data loaders as long-lived caches.

## Database Performance

Database performance rules:

- Use `AsNoTracking()` for every EF-backed GraphQL query path.
- Project only required fields.
- Add indexes for common filters and sort orders.
- Avoid lazy loading.
- Avoid unbounded `Include` chains.
- Inspect generated SQL for complex queries.
- Keep GraphQL field selection and EF projection behavior covered by tests for performance-sensitive fields.

## Large Payload Handling

Large payload rules:

- Bound input list sizes.
- Bound string lengths.
- Avoid returning very large nested object graphs.
- Prefer paged child collections.
- Use file/object storage references for large binary content instead of embedding bytes in GraphQL responses.
