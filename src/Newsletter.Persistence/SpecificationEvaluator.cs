using Microsoft.EntityFrameworkCore;
using Newsletter.Kernel.Persistence;

namespace Newsletter.Persistence;

internal static class SpecificationEvaluator
{
    public static IQueryable<T> Apply<T>(this IQueryable<T> source, Specification<T> specification)
        where T : Entity
    {
        var query = specification.IsReadOnly ? source.AsNoTracking() : source;

        if (specification.Criteria is not null)
        {
            query = query.Where(specification.Criteria);
        }

        if (specification.OrderKey is not null)
        {
            query = specification.IsDescending
                ? query.OrderByDescending(specification.OrderKey)
                : query.OrderBy(specification.OrderKey);
        }

        if (specification.Limit is { } limit)
        {
            query = query.Take(limit);
        }

        return query;
    }
}
