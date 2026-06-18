using GraphqlDataService.Configuration;
using GraphqlDataService.Data;
using GraphqlDataService.Extensions;
using GraphqlDataService.Services.Contracts;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

builder.Host.UseSerilog((context, _, loggerConfiguration) =>
{
    loggerConfiguration
        .ReadFrom.Configuration(context.Configuration)
        .Enrich.FromLogContext();
});

builder.Services
    .AddValidatedConfiguration(builder.Configuration, builder.Environment)
    .AddDatabase(builder.Configuration)
    .AddProductServices()
    .AddGraphqlDataService(builder.Environment)
    .AddServiceHealthChecks();

var app = builder.Build();

await app.Services.SeedSampleDataAsync();

app.UseSerilogRequestLogging();

app.MapHealthChecks("/health/live");
app.MapHealthChecks("/health/ready");
app.MapGet("/exports/{exportId}/download", async (
    string exportId,
    IExportDownloadService downloadService,
    CancellationToken cancellationToken) =>
{
    var download = await downloadService.GetDownloadAsync(exportId, cancellationToken);

    if (download is null)
    {
        return Results.NotFound();
    }

    return Results.File(
        download.Stream,
        download.ContentType,
        download.FileName,
        lastModified: download.LastModifiedUtc);
});
app.MapGraphQL("/graphql");

await app.ExportGraphqlSchemaAsync("schema.graphql");

app.Run();

public partial class Program;
