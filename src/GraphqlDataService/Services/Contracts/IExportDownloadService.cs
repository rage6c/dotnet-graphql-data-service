using GraphqlDataService.Services.Exports;

namespace GraphqlDataService.Services.Contracts;

public interface IExportDownloadService
{
    Task<ExportDownload?> GetDownloadAsync(
        string exportId,
        CancellationToken cancellationToken);
}
