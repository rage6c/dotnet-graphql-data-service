using System.ComponentModel.DataAnnotations;
using GraphqlDataService.Data;
using GraphqlDataService.GraphQL.Contracts;
using GreenDonut;
using Microsoft.EntityFrameworkCore;

namespace GraphqlDataService.GraphQL.DataLoaders;

public abstract class DataLoader<T, E>(
    IBatchScheduler batchScheduler,
    AppDbContext dbContext)
    : BatchDataLoader<int, T>(batchScheduler, new DataLoaderOptions())
    where T : class
    where E : class
{
    protected abstract IQueryable<KeyValuePair<int, T>> ProjectBatch(
        IQueryable<E> query,
        int[] keys);

    protected abstract IQueryable<T> ProjectPage(IQueryable<E> query);

    protected override async Task<IReadOnlyDictionary<int, T>> LoadBatchAsync(
        IReadOnlyList<int> keys,
        CancellationToken cancellationToken)
    {
        var normalizedKeys = keys
            .Where(key => key > 0)
            .Distinct()
            .ToArray();

        if (normalizedKeys.Length == 0)
        {
            return new Dictionary<int, T>();
        }

        var query = dbContext.Set<E>().AsNoTracking();
        return await ProjectBatch(query, normalizedKeys)
            .ToDictionaryAsync(item => item.Key, item => item.Value, cancellationToken);
    }

    public async Task<PagedResult<T>> LoadPageAsync(
        int pageNumber,
        int pageSize,
        Func<IQueryable<E>, IOrderedQueryable<E>> sortExpression,
        CancellationToken cancellationToken)
    {
        if (pageNumber < 1)
        {
            throw new ValidationException("Page number must be greater than zero.");
        }

        if (pageSize < 1)
        {
            throw new ValidationException("Page size must be greater than zero.");
        }

        var query = ProjectPage(sortExpression(dbContext.Set<E>().AsNoTracking()));
        var totalCount = await query.CountAsync(cancellationToken);
        var items = await query
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return new PagedResult<T>(items, pageNumber, pageSize, totalCount);
    }
}
