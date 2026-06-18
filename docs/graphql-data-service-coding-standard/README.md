# GraphQL Data Service Coding Standard

Focused topic files for the C#/.NET GraphQL data service coding standard.

Use this folder as the source of truth for code-first GraphQL schema, resolver, service, EF Core, and operational implementation patterns. Load only the topic files needed for the current change so LLM context stays focused.

Use [SKILL.md](SKILL.md) as the skill entry point when applying this standard through Codex.

See [SKILL.md](SKILL.md#non-negotiable-defaults) for the non-negotiable defaults. Load topic files below as needed.

| File | Contents |
| --- | --- |
| [01-project-structure-naming.md](01-project-structure-naming.md) | Project structure and naming conventions |
| [02-configuration.md](02-configuration.md) | Strongly typed configuration objects, options pattern, environment config, and startup validation |
| [03-schema-resolvers-operations.md](03-schema-resolvers-operations.md) | Code-first schema design, queries, mutations, subscriptions, inputs, payloads, and resolver rules |
| [04-contracts-services-linq-transactions.md](04-contracts-services-linq-transactions.md) | GraphQL contracts, service contracts, business services, LINQ, and transactions |
| [05-ef-errors-validation.md](05-ef-errors-validation.md) | EF Core Fluent API mapping, mandatory schemas, GraphQL error handling, and validation |
| [06-dependency-injection.md](06-dependency-injection.md) | DI lifetimes, resolver dependencies, data loaders, captive dependencies, Scrutor, and open generics |
| [07-logging-observability.md](07-logging-observability.md) | Structured logging, Serilog configuration, operation names, correlation, metrics, and tracing |
| [08-program-cs.md](08-program-cs.md) | Program.cs composition root, GraphQL server registration, DI, middleware ordering, and startup rules |
| [09-async-performance-pagination.md](09-async-performance-pagination.md) | Async method signatures, CancellationToken propagation, database performance, pagination, and complexity controls |
| [10-formatting-and-style.md](10-formatting-and-style.md) | EditorConfig, .NET analyzers, nullable reference types, file organization, and style rules |
| [11-schema-versioning-documentation.md](11-schema-versioning-documentation.md) | GraphQL schema evolution, deprecation, documentation, persisted operations, and breaking changes |
| [12-health-checks-background-services.md](12-health-checks-background-services.md) | Liveness and readiness probes, health check implementations, background services, and graceful shutdown |
| [13-unit-testing-xunit.md](13-unit-testing-xunit.md) | Unit testing with xUnit, resolver tests, service tests, schema tests, snapshot tests, and coverage requirements |
| [14-package-version-vulnerability-checks.md](14-package-version-vulnerability-checks.md) | NuGet package version, deprecation, vulnerability, and lock-file checks |
| [15-review-checklist-examples.md](15-review-checklist-examples.md) | Review checklist with good and bad code snippets covering all topics |
| [16-export-downloads.md](16-export-downloads.md) | Optional server-side Excel/CSV exports and same-service download URL guidance |

## Suggested Loading Strategy

- Schema or resolver work: `01`, `03`, `04`, `09`, `15`.
- Service-layer work: `01`, `04`, `15`.
- EF changes: `01`, `05`, `09`, `15`.
- Configuration or `Program.cs` work: `02`, `06`, `08`, `15`.
- Data loader work: `03`, `06`, `09`, `15`.
- Logging or operational review: `07`, `12`, `15`.
- GraphQL contract evolution: `03`, `11`, `15`.
- Unit test work: `03`, `04`, `09`, `13`, `15`.
- Dependency updates or vulnerability review: `14`, `15`.
- Server-side Excel/CSV export work: `02`, `03`, `04`, `06`, `08`, `12`, `16`.
