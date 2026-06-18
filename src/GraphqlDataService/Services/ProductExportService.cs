using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Text;
using System.Text.Json;
using ClosedXML.Excel;
using GraphqlDataService.Configuration;
using GraphqlDataService.Data;
using GraphqlDataService.GraphQL.Contracts;
using GraphqlDataService.GraphQL.Inputs;
using GraphqlDataService.GraphQL.Payloads;
using GraphqlDataService.Services.Contracts;
using GraphqlDataService.Services.Exports;
using Microsoft.EntityFrameworkCore;

namespace GraphqlDataService.Services;

public sealed class ProductExportService(
    AppDbContext dbContext,
    ExportConfig exportConfig) : IProductExportService
{
    private const string ReadyStatus = "Ready";
    private const string ExcelContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
    private const string CsvContentType = "text/csv";

    public async Task<RequestExportPayload> RequestAsync(
        RequestProductExportInput input,
        CancellationToken cancellationToken)
    {
        Validator.ValidateObject(input, new ValidationContext(input), validateAllProperties: true);

        var rows = await LoadRowsAsync(input, cancellationToken);
        var exportId = ExportPathHelper.CreateExportId();
        var expiresUtc = DateTime.UtcNow.AddMinutes(exportConfig.ExpiryMinutes);
        var extension = input.Format == ExportFormat.Excel ? "xlsx" : "csv";
        var storedFileName = $"product-export-{exportId}.{extension}";
        var downloadFileName = $"products-{DateTime.UtcNow:yyyyMMddHHmmss}.{extension}";
        var contentType = input.Format == ExportFormat.Excel ? ExcelContentType : CsvContentType;
        var filePath = ExportPathHelper.GetFilePath(exportConfig, storedFileName);
        var metadataPath = ExportPathHelper.GetMetadataPath(exportConfig, exportId);

        try
        {
            await WriteFileAsync(filePath, input.Format, rows, cancellationToken);

            var metadata = new ExportMetadata(
                exportId,
                storedFileName,
                downloadFileName,
                contentType,
                expiresUtc,
                DateTime.UtcNow);

            await File.WriteAllTextAsync(
                metadataPath,
                JsonSerializer.Serialize(metadata),
                cancellationToken);
        }
        catch
        {
            ExportPathHelper.DeleteIfExists(filePath);
            ExportPathHelper.DeleteIfExists(metadataPath);
            throw;
        }

        return new RequestExportPayload(
            exportId,
            ReadyStatus,
            $"/exports/{exportId}/download",
            expiresUtc);
    }

    private async Task<IReadOnlyList<ProductExportRow>> LoadRowsAsync(
        RequestProductExportInput input,
        CancellationToken cancellationToken)
    {
        if (input.CategoryId is <= 0)
        {
            throw new ValidationException("Category id must be greater than zero.");
        }

        var query = dbContext.Products
            .AsNoTracking()
            .Where(product => input.CategoryId == null || product.CategoryId == input.CategoryId)
            .OrderBy(product => product.Name)
            .Select(product => new ProductExportRow(
                product.Id,
                product.CategoryId,
                product.Category!.Name,
                product.Name,
                product.Description,
                product.UnitPrice,
                product.StockQuantity,
                product.CreatedUtc));

        var rows = await query
            .Take(exportConfig.MaxRows + 1)
            .ToListAsync(cancellationToken);

        if (rows.Count > exportConfig.MaxRows)
        {
            throw new ValidationException($"Export exceeds the maximum row count of {exportConfig.MaxRows}.");
        }

        return rows;
    }

    private static async Task WriteFileAsync(
        string filePath,
        ExportFormat format,
        IReadOnlyList<ProductExportRow> rows,
        CancellationToken cancellationToken)
    {
        if (format == ExportFormat.Excel)
        {
            await WriteExcelAsync(filePath, rows, cancellationToken);
            return;
        }

        await WriteCsvAsync(filePath, rows, cancellationToken);
    }

    private static async Task WriteExcelAsync(
        string filePath,
        IReadOnlyList<ProductExportRow> rows,
        CancellationToken cancellationToken)
    {
        using var workbook = new XLWorkbook();
        var worksheet = workbook.Worksheets.Add("Products");
        var headers = new[]
        {
            "Id",
            "Category Id",
            "Category",
            "Name",
            "Description",
            "Unit Price",
            "Stock Quantity",
            "Created UTC"
        };

        for (var index = 0; index < headers.Length; index++)
        {
            worksheet.Cell(1, index + 1).Value = headers[index];
        }

        for (var index = 0; index < rows.Count; index++)
        {
            var row = rows[index];
            var excelRow = index + 2;

            worksheet.Cell(excelRow, 1).Value = row.Id;
            worksheet.Cell(excelRow, 2).Value = row.CategoryId;
            worksheet.Cell(excelRow, 3).Value = row.CategoryName;
            worksheet.Cell(excelRow, 4).Value = row.Name;
            worksheet.Cell(excelRow, 5).Value = row.Description;
            worksheet.Cell(excelRow, 6).Value = row.UnitPrice;
            worksheet.Cell(excelRow, 7).Value = row.StockQuantity;
            worksheet.Cell(excelRow, 8).Value = row.CreatedUtc;
        }

        worksheet.RangeUsed()?.SetAutoFilter();
        worksheet.Columns().AdjustToContents();

        await using var stream = File.Create(filePath);
        workbook.SaveAs(stream);
        await stream.FlushAsync(cancellationToken);
    }

    private static async Task WriteCsvAsync(
        string filePath,
        IReadOnlyList<ProductExportRow> rows,
        CancellationToken cancellationToken)
    {
        var builder = new StringBuilder();
        builder.AppendLine("Id,Category Id,Category,Name,Description,Unit Price,Stock Quantity,Created UTC");

        foreach (var row in rows)
        {
            builder
                .Append(row.Id).Append(',')
                .Append(row.CategoryId).Append(',')
                .Append(EscapeCsv(row.CategoryName)).Append(',')
                .Append(EscapeCsv(row.Name)).Append(',')
                .Append(EscapeCsv(row.Description)).Append(',')
                .Append(row.UnitPrice.ToString(CultureInfo.InvariantCulture)).Append(',')
                .Append(row.StockQuantity).Append(',')
                .Append(row.CreatedUtc.ToString("O", CultureInfo.InvariantCulture))
                .AppendLine();
        }

        await File.WriteAllTextAsync(filePath, builder.ToString(), cancellationToken);
    }

    private static string EscapeCsv(string? value)
    {
        if (string.IsNullOrEmpty(value))
        {
            return string.Empty;
        }

        return value.Contains(',') || value.Contains('"') || value.Contains('\n')
            ? $"\"{value.Replace("\"", "\"\"")}\""
            : value;
    }

    private sealed record ProductExportRow(
        int Id,
        int CategoryId,
        string CategoryName,
        string Name,
        string? Description,
        decimal UnitPrice,
        int StockQuantity,
        DateTime CreatedUtc);
}
