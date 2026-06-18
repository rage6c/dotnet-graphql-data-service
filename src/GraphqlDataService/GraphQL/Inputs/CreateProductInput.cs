using System.ComponentModel.DataAnnotations;

namespace GraphqlDataService.GraphQL.Inputs;

public sealed record CreateProductInput(
    [property: Required] int CategoryId,
    [property: Required, StringLength(120)] string Name,
    [property: StringLength(500)] string? Description,
    [property: Range(0.01, 999999.99)] decimal UnitPrice,
    [property: Range(0, int.MaxValue)] int StockQuantity);
