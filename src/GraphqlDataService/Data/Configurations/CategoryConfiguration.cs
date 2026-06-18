using GraphqlDataService.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GraphqlDataService.Data.Configurations;

public sealed class CategoryConfiguration : IEntityTypeConfiguration<CategoryEntity>
{
    public void Configure(EntityTypeBuilder<CategoryEntity> entity)
    {
        entity.ToTable("Categories", DatabaseSchemas.Catalog);
        entity.HasKey(category => category.Id);

        entity.Property(category => category.Name)
            .IsRequired()
            .HasMaxLength(120);

        entity.HasIndex(category => category.Name)
            .IsUnique();
    }
}
