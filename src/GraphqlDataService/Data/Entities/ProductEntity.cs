namespace GraphqlDataService.Data.Entities;

public sealed class ProductEntity
{
    public int Id { get; set; }

    public int CategoryId { get; set; }

    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }

    public decimal UnitPrice { get; set; }

    public int StockQuantity { get; set; }

    public DateTime CreatedUtc { get; set; }

    public CategoryEntity? Category { get; set; }
}
