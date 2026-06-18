# Logging And Observability

## Structured Logging

Use structured logs with named placeholders.

```csharp
logger.LogInformation(
    "GraphQL operation {OperationName} completed in {ElapsedMilliseconds} ms",
    operationName,
    elapsedMilliseconds);
```

Logging rules:

- Use structured placeholders, not string interpolation.
- Include operation name, operation type, correlation ID, and request ID when available.
- Log unexpected errors at `Error`.
- Log validation and expected business failures at `Information` or `Warning` according to operational value.
- Do not log full GraphQL variables by default.
- Do not log response payloads, secrets, tokens, personal data, or file contents.

## GraphQL Operation Metadata

Operation metadata helps diagnose production behavior.

Metadata rules:

- Encourage clients to send named operations.
- Record anonymous operations separately from named operations.
- Track query depth, selected field count, complexity score, and execution duration when the framework supports it.
- Track data loader batch sizes and cache hit behavior when diagnosing performance.
- Use stable labels with bounded cardinality for metrics.

## Serilog

Use console logging and rolling file logging.

Serilog rules:

- Enrich logs with environment, application name, machine name, correlation ID, and request ID.
- Roll files daily and by size.
- Apply filters to reduce noisy framework logs.
- Keep sensitive fields destructuring-safe.

## Tracing And Metrics

Use traces and metrics for end-to-end diagnosis.

Observability rules:

- Trace GraphQL request execution, resolver hotspots, and EF queries when tracing is enabled.
- Prefer OpenTelemetry-compatible instrumentation when the platform supports it.
- Record request count, error count, duration, active requests, and dependency latency.
- Keep metric dimensions bounded.
- Do not include raw query text or variables in high-cardinality telemetry dimensions.
