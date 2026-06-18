# Schema, Resolvers, And Operations

## Code-First Schema

Design the GraphQL schema in C# first. Query, mutation, subscription, type, input, and payload classes generate the public GraphQL schema. The generated `schema.graphql` file is the review artifact for contract changes.

Schema rules:

- Treat generated `schema.graphql` changes as API contract changes.
- Keep field descriptions, nullability, arguments, inputs, payloads, enum values, and deprecations in code-first type configuration.
- Expose fields that clients need and that the service can support efficiently.
- Keep GraphQL object types separate from EF entities.
- Prefer non-null fields only when the service can always satisfy the value.
- Use consistent scalar choices for IDs, dates, decimals, and JSON-like data.
- Use descriptions for public types, fields, arguments, inputs, and enum values.
- Avoid exposing internal IDs, audit fields, ownership fields, or security fields unless they are intentional API contract fields.
- Avoid catch-all JSON fields unless the data is genuinely schemaless.
- Do not generate GraphQL types directly from EF entities.
- Document the upstream access boundary, tenant/ownership filtering assumptions, and field exposure decisions in the project README.

## Queries

Queries must be read-only from the client perspective.

```csharp
public sealed class ProductQueries
{
    public Task<Product?> GetProductAsync(
        int id,
        IProductService productService,
        CancellationToken cancellationToken) =>
        productService.GetByIdOrDefaultAsync(id, cancellationToken);
}
```

Query rules:

- Keep resolver methods thin.
- Ensure query fields appear in generated `schema.graphql` and are covered by schema tests.
- Delegate business logic and data access orchestration to services or data loaders.
- Use arguments for identity, filtering, sorting, and paging.
- Ensure every EF-backed query path used by a GraphQL query applies `AsNoTracking()`.
- Do not mutate state from query resolvers.
- Do not inject `DbContext` into root query resolvers. A focused projection-only field documented in the project README is the only exception.
- Do not return `IQueryable` from public resolver methods unless the GraphQL framework owns query translation (e.g., `UseProjection`, `UseFiltering`, `UseSorting`) and the field is covered by tests.

## Mutations

Mutations represent commands and workflow transitions.

```csharp
public sealed record CreateProductInput(
    string Name,
    string? Description,
    decimal UnitPrice);

public sealed record CreateProductPayload(
    Product Product);

public sealed class ProductMutations
{
    public async Task<CreateProductPayload> CreateProductAsync(
        CreateProductInput input,
        IProductService productService,
        CancellationToken cancellationToken)
    {
        var product = await productService.CreateAsync(input, cancellationToken);
        return new CreateProductPayload(product);
    }
}
```

Mutation rules:

- Define purpose-specific input types in C#.
- Define purpose-specific payload types in C#.
- Verify generated `schema.graphql` matches the intended input and payload contract.
- Validate input before business operations.
- Use service methods for transactional workflows.
- Do not trust client-provided IDs, timestamps, ownership fields, or security fields.
- Keep mutation names action-oriented and domain-specific, such as `createProduct`, `submitOrder`, or `cancelOrder`.

## Subscriptions

Use subscriptions only for events that clients must receive in near real time.

Subscription rules:

- Publish domain events from services, not directly from persistence code.
- Keep payloads small and stable.
- Do not expose sensitive event data.
- Document delivery semantics and whether missed events can be replayed.
- Include tests for authorization, filtering, and event payload shape when subscriptions are used.

## Field Resolvers

Field resolvers must avoid N+1 queries.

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

public sealed class OrderType : ObjectType<Order>
{
    protected override void Configure(IObjectTypeDescriptor<Order> descriptor)
    {
        descriptor
            .Field("customer")
            .ResolveWith<OrderResolvers>(resolver =>
                resolver.GetCustomerAsync(default!, default!, default));
    }
}

public sealed class OrderResolvers
{
    public Task<Customer?> GetCustomerAsync(
        [Parent] Order order,
        CustomerByIdDataLoader dataLoader,
        CancellationToken cancellationToken) =>
        dataLoader.LoadAsync(order.CustomerId, cancellationToken);
}

public sealed class ProductQueries
{
    public Task<PagedResult<Product>> GetProductsAsync(
        int pageNumber,
        int pageSize,
        ProductByIdDataLoader productByIdDataLoader,
        CancellationToken cancellationToken) =>
        productByIdDataLoader.LoadPageAsync(
            pageNumber, pageSize,
            query => query.OrderBy(product => product.Name),
            cancellationToken);
}
```

Resolver rules:

- Keep resolver code small and deterministic.
- Bind field resolvers through the framework's code-first type configuration pattern.
- Use data loaders for related-object lookups.
- Use a single-entity data loader for every resolver that loads one entity by key.
- Implement single-entity data loaders by inheriting from abstract `DataLoader<T, E>`, where `T` is the GraphQL query type returned by resolvers and `E` is the EF entity type.
- Use `DataLoader<T, E>.LoadPageAsync(...)` for paged data-loader-backed fields that return `PagedResult<T>`. Pass a sort expression as the required sort parameter.
- Ensure data loader EF queries use `AsNoTracking()`.
- Use services for business rules and workflows.
- Pass `CancellationToken` through the resolver chain.
- Do not perform per-item database or HTTP calls from child resolvers.
- Do not log entire GraphQL variables or response payloads.

Access boundary rules:

- Do not assume internal network placement is a substitute for access-control design.
- Document the authentication and authorization boundary before exposing a field to internal or external clients.
- Keep tenant, ownership, and row-level filtering rules in services or explicit query filters rather than ad hoc resolver logic.

## Inputs And Payloads

Input and payload C# types define the mutation contract and must produce the intended generated schema.

Input rules:

- Keep create and update inputs separate.
- Use nullable input properties for optional update fields.
- Use immutable C# records for input models when possible.
- Reject unknown or unsupported workflow combinations in validation.
- Keep input names stable because renaming fields is a breaking change.

Payload rules:

- Return the changed object when clients commonly need it.
- Include business result fields when useful, such as `accepted`, `status`, or `validationSummary`.
- Do not return raw exception details.
- Prefer GraphQL errors for operation failure and payload fields for expected business results only when the schema has chosen that convention.
