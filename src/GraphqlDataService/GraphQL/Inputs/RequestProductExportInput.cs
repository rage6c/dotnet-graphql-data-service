using System.ComponentModel.DataAnnotations;
using GraphqlDataService.GraphQL.Contracts;

namespace GraphqlDataService.GraphQL.Inputs;

public sealed record RequestProductExportInput(
    [property: Required] ExportFormat Format,
    int? CategoryId);
