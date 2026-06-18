---
name: graphql-data-service-coding-standard
description: C#/.NET code-first GraphQL data service coding standard for EF Core-backed GraphQL services. Load when creating, reviewing, or updating GraphQL API code or generated schema files in this repository.
---

# GraphQL Data Service Coding Standard

Entry point for applying the repository coding standard. Load topic files below as needed.

## Workflow

1. Select the narrowest topic files from the list below for the task.
2. Apply the standard before editing.
3. Prefer existing repository patterns where they already follow the standard.
4. Run `dotnet build`, targeted `dotnet test`, schema validation tests, and package vulnerability checks after changes.

## Topic Routing

- [01-project-structure-naming.md](01-project-structure-naming.md) - Project layout and naming
- [02-configuration.md](02-configuration.md) - Typed configuration, options pattern, environment config
- [03-schema-resolvers-operations.md](03-schema-resolvers-operations.md) - Code-first schema design, resolvers, operations, inputs, and payloads
- [04-contracts-services-linq-transactions.md](04-contracts-services-linq-transactions.md) - GraphQL contracts, services, LINQ rules, and transactions
- [05-ef-errors-validation.md](05-ef-errors-validation.md) - EF Core mapping, GraphQL errors, and validation
- [06-dependency-injection.md](06-dependency-injection.md) - DI lifetimes, resolver dependencies, data loaders, and registration
- [07-logging-observability.md](07-logging-observability.md) - Structured logging, operation metadata, metrics, and tracing
- [08-program-cs.md](08-program-cs.md) - Program.cs composition root and middleware order
- [09-async-performance-pagination.md](09-async-performance-pagination.md) - Async patterns, CancellationToken, pagination, complexity, and performance
- [10-formatting-and-style.md](10-formatting-and-style.md) - EditorConfig, analyzers, and style
- [11-schema-versioning-documentation.md](11-schema-versioning-documentation.md) - Schema evolution, deprecation, and documentation
- [12-health-checks-background-services.md](12-health-checks-background-services.md) - Health checks and background services
- [13-unit-testing-xunit.md](13-unit-testing-xunit.md) - xUnit testing, resolver tests, service tests, schema tests, and coverage requirements
- [14-package-version-vulnerability-checks.md](14-package-version-vulnerability-checks.md) - NuGet vulnerability and version checks
- [15-review-checklist-examples.md](15-review-checklist-examples.md) - Merge review checklist with good and bad examples
- [16-export-downloads.md](16-export-downloads.md) - Optional server-side exports and same-service download URLs

## Non-Negotiable Defaults

- Thin resolvers, GraphQL contracts separate from EF entities, business rules in services.
- Code-first GraphQL definitions generate `schema.graphql`; commit schema changes for review.
- GraphQL introspection queries are enabled only in development.
- Schema fields expose business capabilities, not table structure.
- Input types are purpose-specific. Mutation payloads are explicit and stable.
- Persisted operations are recommended for high-traffic clients and production hardening when the platform supports them.
- Data loaders are required for single-entity and batched related-object lookups.
- Single-entity data loaders inherit from abstract `DataLoader<T, E>`, where `T` is the GraphQL query type returned by resolvers and `E` is the EF entity type.
- `DataLoader<T, E>` provides paged loading through `PagedResult<T>`.
- `PagedResult<T>` is required for paged lists and includes `pageNumber`, `pageSize`, and `totalCount`.
- Typed configuration validated at startup, registered as singletons.
- EF Core Fluent API mapping with `HasDefaultSchema` and `ToTable` per table. Entities free of mapping annotations.
- `AsNoTracking()` is mandatory for every EF-backed GraphQL query path. `Expression<Func<...>>` predicates and selectors for EF query composition. `ids.Contains(entity.Id)` for `WHERE IN`.
- LINQ terminal operations in the owning layer. Transactions for multi-step consistency.
- Console + rolling file logging. Structured placeholders only.
- `xunit.v3`, isolate database/framework boundaries, coverage: overall 80%, new code 90%.
- Consistent GraphQL errors with extension codes. Input validation before business operations.
- Package vulnerability and deprecation checks when dependencies change.
- Authentication and authorization middleware are not in scope; document the upstream access boundary, tenant/ownership filtering assumptions, and field exposure decisions in the project README.
- Server-side Excel/CSV exports are optional. When implemented, GraphQL returns export metadata and the file is downloaded through a protected same-service HTTP endpoint or object-storage URL, never as GraphQL bytes.

## Review Posture

Lead with findings ordered by severity and include file/line references. Check [15-review-checklist-examples.md](15-review-checklist-examples.md) before summarizing.
