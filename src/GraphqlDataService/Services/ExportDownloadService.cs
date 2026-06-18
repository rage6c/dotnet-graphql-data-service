using System.Text.Json;
using GraphqlDataService.Configuration;
using GraphqlDataService.Services.Contracts;
using GraphqlDataService.Services.Exports;

namespace GraphqlDataService.Services;

public sealed class ExportDownloadService(ExportConfig exportConfig) : IExportDownloadService
{
    public async Task<ExportDownload?> GetDownloadAsync(
        string exportId,
        CancellationToken cancellationToken)
    {
        if (!ExportPathHelper.IsValidExportId(exportId))
        {
            return null;
        }

        var metadataPath = ExportPathHelper.GetMetadataPath(exportConfig, exportId);

        if (!File.Exists(metadataPath))
        {
            return null;
        }

        var metadata = JsonSerializer.Deserialize<ExportMetadata>(
            await File.ReadAllTextAsync(metadataPath, cancellationToken));

        if (metadata is null || metadata.ExportId != exportId)
        {
            return null;
        }

        var filePath = ExportPathHelper.GetFilePath(exportConfig, metadata.StoredFileName);

        if (metadata.ExpiresUtc <= DateTime.UtcNow)
        {
            ExportPathHelper.DeleteIfExists(filePath);
            ExportPathHelper.DeleteIfExists(metadataPath);
            return null;
        }

        if (!File.Exists(filePath))
        {
            return null;
        }

        var stream = File.OpenRead(filePath);
        return new ExportDownload(
            stream,
            metadata.ContentType,
            metadata.DownloadFileName,
            File.GetLastWriteTimeUtc(filePath));
    }
}
