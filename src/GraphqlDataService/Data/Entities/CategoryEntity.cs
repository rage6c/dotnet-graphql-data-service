namespace GraphqlDataService.Data.Entities;

public sealed class CategoryEntity
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public ICollection<ProductEntity> Products { get; set; } = [];
}
