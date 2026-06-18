using System.Security.Cryptography;
using System.Text.RegularExpressions;
using GraphqlDataService.Configuration;

namespace GraphqlDataService.Services.Exports;

internal static partial class ExportPathHelper
{
    public static string CreateExportId() =>
        Convert.ToHexString(RandomNumberGenerator.GetBytes(16)).ToLowerInvariant();

    public static bool IsValidExportId(string exportId) =>
        ExportIdRegex().IsMatch(exportId);

    public static string GetMetadataPath(ExportConfig config, string exportId) =>
        GetSafePath(config, $"{exportId}.json");

    public static string GetFilePath(ExportConfig config, string storedFileName) =>
        GetSafePath(config, storedFileName);

    public static void DeleteIfExists(string path)
    {
        if (File.Exists(path))
        {
            File.Delete(path);
        }
    }

    private static string GetSafePath(ExportConfig config, string fileName)
    {
        var root = System.IO.Path.GetFullPath(config.StorageRoot);
        var path = System.IO.Path.GetFullPath(System.IO.Path.Combine(root, fileName));

        if (!path.StartsWith(root + System.IO.Path.DirectorySeparatorChar, StringComparison.Ordinal))
        {
            throw new InvalidOperationException("Export path escaped the configured storage root.");
        }

        return path;
    }

    [GeneratedRegex("^[a-f0-9]{32}$", RegexOptions.CultureInvariant)]
    private static partial Regex ExportIdRegex();
}
