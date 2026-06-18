# Health Checks And Background Services

## Health Checks

Expose separate liveness and readiness checks.

Health check rules:

- Liveness checks should verify the process can respond.
- Readiness checks should verify required dependencies such as database connectivity.
- Keep health responses safe for production.
- Do not expose secrets or connection strings.
- Keep health checks fast and bounded by timeouts.
- Map health checks separately from `/graphql`.

Recommended endpoints:

| Endpoint | Purpose |
| --- | --- |
| `/health/live` | Process liveness |
| `/health/ready` | Dependency readiness |

## GraphQL Availability

GraphQL availability rules:

- Health checks should not execute arbitrary GraphQL operations.
- Add startup schema validation so invalid schema configuration fails fast.
- Monitor GraphQL execution errors separately from process health.
- Keep development GraphQL tooling out of readiness checks.

## Background Services

Use background services for polling, cache warmup, outbox publishing, and scheduled maintenance when required.

Background service rules:

- Prefer `BackgroundService` for long-running loops.
- Create scopes for scoped dependencies.
- Propagate cancellation and stop gracefully.
- Use bounded delays and backoff after failures.
- Log startup, shutdown, and unexpected errors.
- Do not block application shutdown indefinitely.
- Keep background services out of resolver execution paths.

## Testing

Background service testing rules:

- Test loop bodies through focused services where possible.
- Mock database and framework boundaries.
- Use fake clocks or controlled delays.
- Verify cancellation behavior for long-running operations.
