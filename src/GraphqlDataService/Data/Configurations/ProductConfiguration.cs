using GraphqlDataService.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GraphqlDataService.Data.Configurations;

public sealed class ProductConfiguration : IEntityTypeConfiguration<ProductEntity>
{
    public void Configure(EntityTypeBuilder<ProductEntity> entity)
    {
        entity.ToTable("Products", DatabaseSchemas.Catalog);
        entity.HasKey(product => product.Id);

        entity.Property(product => product.Name)
            .IsRequired()
            .HasMaxLength(120);

        entity.Property(product => product.Description)
            .HasMaxLength(500);

        entity.Property(product => product.UnitPrice)
            .HasPrecision(18, 2);

        entity.HasOne(product => product.Category)
            .WithMany(category => category.Products)
            .HasForeignKey(product => product.CategoryId);

        entity.HasIndex(product => product.Name);
        entity.HasIndex(product => product.CategoryId);
    }
}
