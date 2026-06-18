namespace GraphqlDataService.Services.Exports;

internal sealed record ExportMetadata(
    string ExportId,
    string StoredFileName,
    string DownloadFileName,
    string ContentType,
    DateTime ExpiresUtc,
    DateTime CreatedUtc);
