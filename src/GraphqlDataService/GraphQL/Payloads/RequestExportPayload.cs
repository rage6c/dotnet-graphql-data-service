namespace GraphqlDataService.GraphQL.Payloads;

public sealed record RequestExportPayload(
    string ExportId,
    string Status,
    string? DownloadUrl,
    DateTime ExpiresUtc);
