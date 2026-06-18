# Unit Testing With xUnit

Use `xunit.v3` for unit tests.

## Test Project Structure

Mirror the production folder structure in the test project.

```text
tests/
  GraphqlDataService.Tests/
    GraphQL/
      Queries/
      Mutations/
      DataLoaders/
      Schema/
    Services/
    Data/
```

## Naming

Test naming rules:

- Use descriptive test names that state behavior.
- Use `Method_State_ExpectedResult` or a readable sentence-style convention consistently.
- Keep arrange, act, and assert sections clear.

## Resolver Tests

Resolver tests verify thin orchestration.

Resolver test rules:

- Mock services and data loaders.
- Verify resolvers pass inputs and cancellation tokens correctly.
- Verify resolver methods do not perform business logic.
- Test nullable missing-object behavior.
- Test mutation payload shapes.

## Service Tests

Service test rules:

- Mock database and framework boundaries.
- Use EF test doubles carefully; prefer provider behavior that matches production for query translation tests.
- Test validation, expected exceptions, mapping, and transaction behavior.
- Do not call real infrastructure services.

## Data Loader Tests

Data loader test rules:

- Verify single-entity loaders inherit from `DataLoader<T, E>` or exercise the shared base behavior through a concrete loader.
- Verify `DataLoader<T, E>.LoadPageAsync(...)` returns `PagedResult<T>` with correct `items`, `pageNumber`, `pageSize`, and `totalCount`.
- Verify EF-backed query and data loader paths use `AsNoTracking()`.
- Verify batching by multiple keys.
- Verify de-duplication.
- Verify missing-key behavior.
- Verify key-to-result mapping.
- Verify cancellation propagation.

## Schema Tests

Schema tests protect the public contract.

Schema test rules:

- Build the schema from code-first registration in tests.
- Verify important root fields and custom field resolvers are registered.
- Validate that important fields, inputs, payloads, descriptions, and deprecations exist.
- Use schema snapshot tests generated from the executable schema when the project supports stable snapshots.
- Review schema snapshots as API contract changes, not as noise.
- Fail tests when generated executable schema differs from committed `schema.graphql` unexpectedly.

## GraphQL Operation Tests

Operation test rules:

- Execute representative queries and mutations through the GraphQL executor.
- Verify data shape, error codes, and nullability behavior.
- Test validation failures.
- Test pagination defaults, maximum page sizes, `pageNumber`, `pageSize`, and `totalCount`.
- Test N+1-sensitive fields with query count or data loader assertions when practical.

## Coverage Requirements

Coverage rules:

- Overall coverage target: 80%.
- New code coverage target: 90%.
- Critical business services, validation, error mapping, and schema evolution paths require focused tests.
- Do not chase coverage with low-value tests that only assert framework behavior.
