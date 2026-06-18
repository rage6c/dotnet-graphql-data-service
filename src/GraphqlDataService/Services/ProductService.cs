using System.ComponentModel.DataAnnotations;
using GraphqlDataService.Configuration;
using GraphqlDataService.Data;
using GraphqlDataService.Data.Entities;
using GraphqlDataService.GraphQL.Contracts;
using GraphqlDataService.GraphQL.Errors;
using GraphqlDataService.GraphQL.Inputs;
using GraphqlDataService.Services.Contracts;
using Microsoft.EntityFrameworkCore;

namespace GraphqlDataService.Services;

public sealed class ProductService(
    AppDbContext dbContext,
    GraphqlConfig graphqlConfig) : IProductService
{
    public async Task<Product?> GetByIdOrDefaultAsync(
        int id,
        CancellationToken cancellationToken)
    {
        return await dbContext.Products
            .AsNoTracking()
            .Where(product => product.Id == id)
            .Select(product => ToContract(product))
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Product>> GetByIdsAsync(
        IReadOnlyCollection<int> ids,
        CancellationToken cancellationToken)
    {
        var productIds = ids
            .Where(id => id > 0)
            .Distinct()
            .ToArray();

        if (productIds.Length == 0)
        {
            return [];
        }

        return await dbContext.Products
            .AsNoTracking()
            .Where(product => productIds.Contains(product.Id))
            .OrderBy(product => product.Name)
            .Select(product => ToContract(product))
            .ToListAsync(cancellationToken);
    }

    public async Task<PagedResult<Product>> GetPagedAsync(
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken)
    {
        if (pageNumber < 1)
        {
            throw new ValidationException("Page number must be greater than zero.");
        }

        if (pageSize < 1 || pageSize > graphqlConfig.MaxPageSize)
        {
            throw new ValidationException($"Page size must be between 1 and {graphqlConfig.MaxPageSize}.");
        }

        var query = dbContext.Products
            .AsNoTracking()
            .OrderBy(product => product.Name);

        var totalCount = await query.CountAsync(cancellationToken);
        var items = await query
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .Select(product => ToContract(product))
            .ToListAsync(cancellationToken);

        return new PagedResult<Product>(items, pageNumber, pageSize, totalCount);
    }

    public async Task<Product> CreateAsync(
        CreateProductInput input,
        CancellationToken cancellationToken)
    {
        Validator.ValidateObject(input, new ValidationContext(input), validateAllProperties: true);

        var categoryExists = await dbContext.Categories
            .AsNoTracking()
            .AnyAsync(category => category.Id == input.CategoryId, cancellationToken);

        if (!categoryExists)
        {
            throw new NotFoundException($"Category with id {input.CategoryId} was not found.");
        }

        var duplicateNameExists = await dbContext.Products
            .AsNoTracking()
            .AnyAsync(product => product.Name == input.Name, cancellationToken);

        if (duplicateNameExists)
        {
            throw new ConflictException($"Product with name '{input.Name}' already exists.");
        }

        var entity = new ProductEntity
        {
            CategoryId = input.CategoryId,
            Name = input.Name.Trim(),
            Description = input.Description?.Trim(),
            UnitPrice = input.UnitPrice,
            StockQuantity = input.StockQuantity,
            CreatedUtc = DateTime.UtcNow
        };

        dbContext.Products.Add(entity);
        await dbContext.SaveChangesAsync(cancellationToken);

        return ToContract(entity);
    }

    private static Product ToContract(ProductEntity product) =>
        new(
            product.Id,
            product.CategoryId,
            product.Name,
            product.Description,
            product.UnitPrice,
            product.StockQuantity,
            product.CreatedUtc);
}
