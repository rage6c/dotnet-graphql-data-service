using System.Net.Http.Json;
using System.Text.Json;
using ClosedXML.Excel;
using HotChocolate.Execution;
using Microsoft.AspNetCore.Mvc.Testing;

namespace GraphqlDataService.Tests;

public sealed class GraphqlEndpointTests(WebApplicationFactory<Program> factory)
    : IClassFixture<WebApplicationFactory<Program>>
{
    [Fact]
    public async Task ProductsQuery_ReturnsPagedResult()
    {
        var client = factory.CreateClient();
        var cancellationToken = TestContext.Current.CancellationToken;
        var response = await client.PostAsJsonAsync(
            "/graphql",
            new
            {
                query = """
                    query {
                      products(pageNumber: 1, pageSize: 2) {
                        pageNumber
                        pageSize
                        totalCount
                        items {
                          id
                          name
                          category {
                            id
                            name
                          }
                        }
                      }
                    }
                    """
            },
            cancellationToken);

        response.EnsureSuccessStatusCode();

        using var payload = JsonDocument.Parse(
            await response.Content.ReadAsStringAsync(cancellationToken));
        var products = payload.RootElement
            .GetProperty("data")
            .GetProperty("products");

        Assert.Equal(1, products.GetProperty("pageNumber").GetInt32());
        Assert.Equal(2, products.GetProperty("pageSize").GetInt32());
        Assert.True(products.GetProperty("totalCount").GetInt32() >= 3);
        Assert.Equal(2, products.GetProperty("items").GetArrayLength());
    }

    [Fact]
    public async Task Schema_IncludesPagedResultAndProductFields()
    {
        var client = factory.CreateClient();
        var cancellationToken = TestContext.Current.CancellationToken;
        var response = await client.PostAsJsonAsync(
            "/graphql",
            new
            {
                query = """
                    query {
                      __type(name: "PagedResultOfProduct") {
                        fields {
                          name
                        }
                      }
                    }
                    """
            },
            cancellationToken);

        response.EnsureSuccessStatusCode();

        var json = await response.Content.ReadAsStringAsync(cancellationToken);

        Assert.Contains("pageNumber", json);
        Assert.Contains("pageSize", json);
        Assert.Contains("totalCount", json);
    }

    [Fact]
    public async Task RequestProductExport_ReturnsMetadataAndDownloadUrl()
    {
        var client = factory.CreateClient();
        var cancellationToken = TestContext.Current.CancellationToken;
        var response = await client.PostAsJsonAsync(
            "/graphql",
            new
            {
                query = """
                    mutation {
                      requestProductExport(input: { format: EXCEL }) {
                        exportId
                        status
                        downloadUrl
                        expiresUtc
                      }
                    }
                    """
            },
            cancellationToken);

        response.EnsureSuccessStatusCode();

        using var payload = JsonDocument.Parse(
            await response.Content.ReadAsStringAsync(cancellationToken));
        var export = payload.RootElement
            .GetProperty("data")
            .GetProperty("requestProductExport");
        var downloadUrl = export.GetProperty("downloadUrl").GetString();

        Assert.Equal("Ready", export.GetProperty("status").GetString());
        Assert.Matches("^[a-f0-9]{32}$", export.GetProperty("exportId").GetString());
        Assert.StartsWith("/exports/", downloadUrl);

        var downloadResponse = await client.GetAsync(downloadUrl, cancellationToken);
        downloadResponse.EnsureSuccessStatusCode();

        Assert.Equal(
            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
            downloadResponse.Content.Headers.ContentType?.MediaType);

        await using var stream = await downloadResponse.Content.ReadAsStreamAsync(cancellationToken);
        using var workbook = new XLWorkbook(stream);
        var worksheet = workbook.Worksheet("Products");

        Assert.Equal("Id", worksheet.Cell(1, 1).GetString());
        Assert.Equal("Name", worksheet.Cell(1, 4).GetString());
        Assert.False(worksheet.Cell(2, 1).IsEmpty());
    }

    [Fact]
    public async Task ExportDownload_MalformedExportId_ReturnsNotFound()
    {
        var client = factory.CreateClient();
        var response = await client.GetAsync(
            "/exports/../../appsettings/download",
            TestContext.Current.CancellationToken);

        Assert.Equal(System.Net.HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task GeneratedSchema_MatchesCommittedSchemaSnapshot()
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        var executor = await factory.Services.GetRequestExecutorAsync(cancellationToken: cancellationToken);
        var generatedSchema = NormalizeSchema(executor.Schema.ToString());
        var committedSchema = NormalizeSchema(
            await File.ReadAllTextAsync(GetCommittedSchemaPath(), cancellationToken));

        Assert.Equal(committedSchema, generatedSchema);
    }

    private static string NormalizeSchema(string schema) =>
        schema.ReplaceLineEndings("\n").Trim();

    private static string GetCommittedSchemaPath()
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);

        while (directory is not null)
        {
            var schemaPath = Path.Combine(
                directory.FullName,
                "src",
                "GraphqlDataService",
                "schema.graphql");

            if (File.Exists(schemaPath))
            {
                return schemaPath;
            }

            directory = directory.Parent;
        }

        throw new FileNotFoundException("Unable to locate committed schema.graphql.");
    }
}
