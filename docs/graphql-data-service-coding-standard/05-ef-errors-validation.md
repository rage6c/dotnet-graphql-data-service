# EF Core, Errors, And Validation

## EF Core Data Layer

Use Fluent API for EF Core mapping. Keep entity classes as persistence POCOs without EF mapping annotations. Every EF model must define a default schema and every mapped table must explicitly declare its table name and schema.

```csharp
public sealed class ProductEntity
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal UnitPrice { get; set; }
}
```

```csharp
public static class DatabaseSchemas
{
    public const string Catalog = "catalog";
}

public sealed class ProductConfiguration : IEntityTypeConfiguration<ProductEntity>
{
    public void Configure(EntityTypeBuilder<ProductEntity> entity)
    {
        entity.ToTable("Products", DatabaseSchemas.Catalog);
        entity.HasKey(product => product.Id);

        entity.Property(product => product.Name)
            .IsRequired()
            .HasMaxLength(120);

        entity.Property(product => product.UnitPrice)
            .HasPrecision(18, 2);
    }
}
```

EF Core rules:

- Configure keys, required fields, max lengths, precision, indexes, relationships, conversions, query filters, and table mapping with Fluent API.
- Do not use EF mapping annotations such as `[Key]`, `[Required]`, `[StringLength]`, `[Precision]`, `[Index]`, `[Table]`, or `[Column]` on entity classes.
- Define a mandatory default schema with `modelBuilder.HasDefaultSchema(...)` for every `DbContext`.
- Define a mandatory schema for each mapped table with `entity.ToTable("TableName", schemaName)`.
- Keep schema names in constants.
- Do not rely on implicit provider defaults such as `dbo` or `public`.
- Move mapping into `IEntityTypeConfiguration<TEntity>` classes and register them with `ApplyConfigurationsFromAssembly`.
- Use `DbSet<TEntity>` only in the data and service layers.
- Use `AsNoTracking()` for every EF-backed GraphQL query path.
- Avoid lazy loading unless the project explicitly standardizes on it.
- Use migrations for production systems.
- Use UTC timestamps for persisted dates.

## GraphQL Error Handling

Use centralized GraphQL error filtering so clients receive consistent error codes and safe messages.

```csharp
public sealed class GraphqlErrorFilter(ILogger<GraphqlErrorFilter> logger) : IErrorFilter
{
    public IError OnError(IError error)
    {
        if (error.Exception is NotFoundException notFoundException)
        {
            return error
                .WithMessage(notFoundException.Message)
                .WithCode("NOT_FOUND");
        }

        logger.LogError(error.Exception, "Unhandled GraphQL error");

        return error
            .WithMessage("An unexpected error occurred.")
            .WithCode("INTERNAL_ERROR")
            .RemoveException();
    }
}
```

Error rules:

- Use custom exceptions for expected application failures.
- Map expected failures to stable GraphQL extension codes such as `NOT_FOUND`, `CONFLICT`, `VALIDATION_ERROR`, and `INTERNAL_ERROR`.
- Do not expose stack traces, database internals, connection strings, or provider error messages.
- Log unexpected exceptions as errors.
- Include operation name and correlation ID in logs when available.
- Keep user-facing error messages concise and safe.
- Do not return GraphQL errors for nullable relationship fields when the related object simply does not exist.

## Validation

Use a layered validation approach.

Validation rules:

- Use GraphQL input types for shape-level validation.
- Use data annotations or a validation library for simple field validation.
- Use service-level validation for rules that require database access.
- Trim user-facing string values before persistence.
- Reject invalid IDs, invalid enum values, invalid ranges, and unsupported state transitions.
- Enforce maximum page sizes and bounded list inputs.
- Use meaningful validation messages where possible.
- Never rely only on client-side validation.
