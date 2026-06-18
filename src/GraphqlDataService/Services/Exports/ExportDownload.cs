namespace GraphqlDataService.Services.Exports;

public sealed record ExportDownload(
    Stream Stream,
    string ContentType,
    string FileName,
    DateTimeOffset? LastModifiedUtc);
