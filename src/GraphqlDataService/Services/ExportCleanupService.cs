using System.Text.Json;
using GraphqlDataService.Configuration;
using GraphqlDataService.Services.Exports;

namespace GraphqlDataService.Services;

public sealed class ExportCleanupService(
    ExportConfig exportConfig,
    ILogger<ExportCleanupService> logger) : BackgroundService
{
    private static readonly TimeSpan CleanupInterval = TimeSpan.FromMinutes(5);

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            CleanupExpiredExports();
            await Task.Delay(CleanupInterval, stoppingToken);
        }
    }

    private void CleanupExpiredExports()
    {
        foreach (var metadataPath in Directory.EnumerateFiles(exportConfig.StorageRoot, "*.json"))
        {
            try
            {
                var metadata = JsonSerializer.Deserialize<ExportMetadata>(
                    File.ReadAllText(metadataPath));

                if (metadata is null || metadata.ExpiresUtc > DateTime.UtcNow)
                {
                    continue;
                }

                ExportPathHelper.DeleteIfExists(ExportPathHelper.GetFilePath(exportConfig, metadata.StoredFileName));
                ExportPathHelper.DeleteIfExists(metadataPath);
            }
            catch (Exception exception)
            {
                logger.LogWarning(exception, "Failed to clean up expired export metadata {MetadataPath}", metadataPath);
            }
        }
    }
}
