namespace GraphqlDataService.GraphQL.Contracts;

public sealed record Product(
    int Id,
    int CategoryId,
    string Name,
    string? Description,
    decimal UnitPrice,
    int StockQuantity,
    DateTime CreatedUtc);
