# Schema Versioning And Documentation

## Schema Evolution

GraphQL schemas evolve by adding fields and deprecating fields before removal. Generated `schema.graphql` diffs must be reviewed as public API contract diffs.

Evolution rules:

- Add optional fields instead of changing existing field meaning.
- Add new input fields as nullable unless all clients can provide them.
- Do not rename fields without a deprecation period.
- Do not change field nullability from nullable to non-null without a compatibility review.
- Do not remove enum values without a deprecation and migration plan.
- Treat changes to IDs, scalar types, argument names, and default values as breaking unless proven otherwise.
- Keep generated schema snapshots aligned with committed `schema.graphql`.
- Do not let C# implementation model changes alter `schema.graphql` as an unnoticed side effect.

## Deprecation

Use GraphQL deprecation metadata in code-first type configuration for fields and enum values that should not be used by new clients.

Deprecation rules:

- Provide clear deprecation reasons.
- Include replacement field names when available.
- Track deprecated field usage before removal.
- Remove deprecated fields only after the agreed support window.
- Keep deprecation changes in release notes.

## Documentation

Generated GraphQL schema documentation is part of the API contract.

Documentation rules:

- Add descriptions in code-first type configuration for public types, fields, inputs, arguments, enum values, and mutations.
- Explain units, formats, and timezone assumptions.
- Document pagination behavior, including `pageNumber`, `pageSize`, and `totalCount`.
- Document whether a mutation is idempotent.
- Do not document implementation details or database table names.

## Persisted Operations

Persisted operations are recommended for high-traffic clients and production hardening when supported by the platform.

Persisted operation rules:

- Store named operations under source control or approved operation storage.
- Review operation shape, depth, and cost before approval.
- Keep operation names stable.
- Reject unknown persisted operation IDs in locked-down environments.
- Do not allow arbitrary downstream GraphQL forwarding.

## Migration Strategy

Deploy schema changes so clients are never forced into breaking upgrades at runtime.

Migration rules:

- Deploy additive schema changes (new types, new fields, new optional arguments) independently from removal.
- Never remove a field, type, or enum value in the same deployment that introduces its replacement.
- Coordinate server and client deployment ordering: server must be capable of serving both old and new client versions during rollouts.
- Maintain backward compatibility through the full deprecation window specified in the project release policy.
- Test schema changes against the previous committed `schema.graphql` to detect unintended breaking diffs before production deployment.

## Breaking Change Review

Review schema changes before merge.

Breaking change checklist:

- Field removed or renamed.
- Field type changed.
- Field nullability changed.
- Argument added as required.
- Argument removed or renamed.
- Enum value removed or renamed.
- Mutation input semantics changed.
- Default paging or sort behavior changed.
- `schema.graphql` changed without matching resolver, service, or test updates.
