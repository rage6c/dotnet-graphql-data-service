# Project Structure And Naming

## Project Structure

Keep the GraphQL transport layer, business services, and persistence models separated.

Recommended folders:

```text
src/
  GraphqlDataService/
    Configuration/
    Data/
      Configurations/
      Entities/
      Migrations/
    GraphQL/
      Queries/
      Mutations/
      Subscriptions/
      Types/
      Inputs/
      Payloads/
      DataLoaders/
      Errors/
      Middleware/
    schema.graphql
    Services/
      Contracts/
    Observability/
    Validation/
tests/
  GraphqlDataService.Tests/
```

Structure rules:

- Keep GraphQL query, mutation, subscription, type, input, payload, data loader, error, and middleware code under `GraphQL/`.
- Keep the generated `schema.graphql` file at a stable repository path.
- Keep business use cases under `Services/`.
- Keep EF entities and mappings under `Data/`.
- Keep configuration objects under `Configuration/`.
- Keep tests close to the behavior they verify using matching folders.
- Do not place business rules directly in GraphQL resolver classes.
- Do not expose EF entity classes from the GraphQL contract or resolver layer.

## Naming Conventions

Use names that describe the GraphQL contract and the business use case.

Recommended names:

- Root operation classes: `ProductQueries`, `ProductMutations`, `ProductSubscriptions`.
- Object type classes: `ProductType`, `OrderType`.
- GraphQL contract models: `Product`, `Order`.
- Input records: `CreateProductInput`, `UpdateProductInput`, `ProductSearchInput`.
- Mutation payload records: `CreateProductPayload`, `UpdateProductPayload`, `DeleteProductPayload`.
- Abstract data loader base: `DataLoader<T, E>`.
- Single-entity data loaders: `ProductByIdDataLoader : DataLoader<Product, ProductEntity>`.
- Collection data loaders: `ProductsByCategoryIdDataLoader`.
- Services: `IProductService`, `ProductService`.
- EF entities: `ProductEntity`, `OrderEntity`.
- EF mapping classes: `ProductConfiguration`, `OrderConfiguration`.
- Configuration objects: `GraphqlConfig`, `DatabaseConfig`.

Naming rules:

- Use `GraphQL` for folder names and user-facing documentation, and `Graphql` in C# type names when following .NET PascalCase conventions.
- Name GraphQL fields with lower camel case.
- Name C# types and members with standard .NET naming conventions.
- Avoid suffixing GraphQL contract models with `Dto` unless the project already standardizes on DTO suffixes.
- Use `Input` for GraphQL input contracts and `Payload` for mutation outputs.
- Use `Async` suffix for async methods.
- Use `CancellationToken cancellationToken` as the final method parameter.
