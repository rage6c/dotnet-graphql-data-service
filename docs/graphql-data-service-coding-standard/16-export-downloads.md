# Export Downloads

Server-side exports are optional. Prefer client-side Excel generation from paged GraphQL query data when the client can safely and efficiently request the rows it needs. Use server-side export only when exports are large, long-running, need consistent server-side formatting, or must run near the data source.

## GraphQL Contract

GraphQL starts the export and returns metadata. Do not return Excel, CSV, or other binary file bytes through GraphQL.

```csharp
public enum ExportFormat
{
    Excel,
    Csv
}

public sealed record RequestProductExportInput(
    ExportFormat Format,
    int? CategoryId);

public sealed record RequestExportPayload(
    string ExportId,
    string Status,
    string? DownloadUrl,
    DateTime ExpiresUtc);

public sealed class ProductExportMutations
{
    public async Task<RequestExportPayload> RequestProductExportAsync(
        RequestProductExportInput input,
        IProductExportService exportService,
        CancellationToken cancellationToken) =>
        await exportService.RequestAsync(input, cancellationToken);
}
```

Contract rules:

- Use a mutation to request or create an export.
- Return metadata such as `exportId`, `status`, `downloadUrl`, and `expiresUtc`.
- Return a nullable `downloadUrl` when export generation is asynchronous and not complete.
- Document whether each export mutation is idempotent.
- Do not expose server file paths, storage keys, or predictable identifiers in the GraphQL payload.
- Keep export filters purpose-specific and bounded.

## Same-Service Download Endpoint

It is acceptable to host the download URL in the same ASP.NET Core service when the endpoint is separate from GraphQL.

Recommended endpoint shape:

```text
GET /exports/{exportId}/download
```

Endpoint rules:

- Use an opaque, unguessable `exportId`.
- Resolve `exportId` through trusted export metadata; do not treat route values as file names or paths.
- Verify the caller is allowed to download the export, or document the upstream access boundary when this service relies on gateway-level authorization.
- Reject expired, missing, already-deleted, or unauthorized exports.
- Stream the file response from a trusted resolved location.
- Use the correct Excel content type: `application/vnd.openxmlformats-officedocument.spreadsheetml.sheet`.
- Set `Content-Disposition` with a safe generated file name.
- Do not expose local paths, storage bucket names, stack traces, or provider errors.
- Map download endpoints outside GraphQL, after health checks and before `app.Run()`.

Safe local-file resolution pattern:

```csharp
app.MapGet("/exports/{exportId}/download", async (
    string exportId,
    IExportDownloadService downloadService,
    CancellationToken cancellationToken) =>
{
    var download = await downloadService.GetDownloadAsync(exportId, cancellationToken);

    if (download is null)
    {
        return Results.NotFound();
    }

    return Results.File(
        download.Stream,
        download.ContentType,
        download.FileName,
        lastModified: download.LastModifiedUtc);
});
```

The download service must own authorization checks, expiry checks, metadata lookup, path normalization, and stream creation.

## Storage And Security

Storage rules:

- Store files outside the application content directory, or use object storage.
- Keep export metadata in durable storage when downloads must survive process restarts.
- Normalize local paths and verify resolved paths stay under the configured export root.
- Never combine a user-supplied route value directly into a file path.
- Generate export IDs with high entropy.
- Apply expiry and cleanup for temporary files.
- Bound export row counts and file sizes.
- Use UTC timestamps for expiry.

Security rules:

- Do not rely on internal network placement as the only access-control decision unless it is explicitly documented.
- Enforce tenant, ownership, and row-level filters before generating the file.
- Do not include sensitive columns unless the export contract explicitly allows them.
- Avoid logging file contents, full query variables, or generated download URLs when they are bearer-style links.
- Prefer short-lived URLs for unauthenticated or gateway-authorized download paths.

## Service Implementation

Export services contain workflow, validation, data access orchestration, and file generation. Resolvers and endpoint delegates stay thin.

```csharp
public interface IProductExportService
{
    Task<RequestExportPayload> RequestAsync(
        RequestProductExportInput input,
        CancellationToken cancellationToken);
}

public interface IExportDownloadService
{
    Task<ExportDownload?> GetDownloadAsync(
        string exportId,
        CancellationToken cancellationToken);
}

public sealed record ExportDownload(
    Stream Stream,
    string ContentType,
    string FileName,
    DateTimeOffset? LastModifiedUtc);
```

Service rules:

- Keep export services free of GraphQL framework dependencies.
- Use `AsNoTracking()` for every EF-backed export query path.
- Project only columns needed by the export.
- Use `ClosedXML`, `OpenXML SDK`, or another approved library for `.xlsx` generation.
- Validate requested format, filters, and maximum row count before generating output.
- Use transactions only when export metadata and file state must be committed consistently.
- Do not return `IQueryable` from export services.

## Configuration

Use typed, validated configuration for export storage and limits.

```csharp
public sealed class ExportConfig
{
    public string StorageRoot { get; init; } = string.Empty;
    public int MaxRows { get; init; } = 10_000;
    public int ExpiryMinutes { get; init; } = 30;
}
```

Configuration rules:

- Register validated export config as a singleton.
- Validate `StorageRoot` exists, is writable, and is outside the application content directory.
- Validate `MaxRows` and `ExpiryMinutes` are positive and bounded.
- Do not place secrets in `appsettings*.json`.

## Testing

Test rules:

- Verify GraphQL export mutations return metadata, not bytes.
- Verify download endpoints reject missing, expired, malformed, and unauthorized export IDs.
- Verify local path resolution cannot escape the configured export root.
- Verify generated `.xlsx` files can be opened and contain expected headers and rows.
- Verify export queries use `AsNoTracking()` and enforce maximum row count.
- Verify cleanup removes expired files without deleting active exports.
