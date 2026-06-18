namespace GraphqlDataService.Configuration;

public sealed class ExportConfig
{
    public string StorageRoot { get; init; } = string.Empty;

    public int MaxRows { get; init; } = 10_000;

    public int ExpiryMinutes { get; init; } = 30;
}
