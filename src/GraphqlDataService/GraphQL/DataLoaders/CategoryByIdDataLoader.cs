using GraphqlDataService.Data;
using GraphqlDataService.Data.Entities;
using GraphqlDataService.GraphQL.Contracts;
using GreenDonut;

namespace GraphqlDataService.GraphQL.DataLoaders;

public sealed class CategoryByIdDataLoader(
    IBatchScheduler batchScheduler,
    AppDbContext dbContext)
    : DataLoader<Category, CategoryEntity>(batchScheduler, dbContext)
{
    protected override IQueryable<KeyValuePair<int, Category>> ProjectBatch(
        IQueryable<CategoryEntity> query,
        int[] keys) =>
        query
            .Where(category => keys.Contains(category.Id))
            .Select(category => new KeyValuePair<int, Category>(
                category.Id,
                new Category(category.Id, category.Name)));

    protected override IQueryable<Category> ProjectPage(IQueryable<CategoryEntity> query) =>
        query
            .OrderBy(category => category.Name)
            .Select(category => new Category(category.Id, category.Name));
}
