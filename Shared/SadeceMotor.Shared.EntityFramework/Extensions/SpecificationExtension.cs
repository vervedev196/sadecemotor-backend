using Microsoft.EntityFrameworkCore;
using SadeceMotor.Shared.Interfaces;

namespace SadeceMotor.Shared.EntityFramework.Extensions;

public static class SpecificationExtension
{
    public static IQueryable<TEntity> Specify<TEntity>(this IQueryable<TEntity> inputQuery, ISpecification<TEntity> specification) where TEntity : class, IEntity
    {
        var query = inputQuery;
        
        if (specification.Criteria != null)
        {
            query = query.Where(specification.Criteria);
        }
        
        if (specification.OrderBy != null)
        {
            query = query.OrderBy(specification.OrderBy);
        }
        else if (specification.OrderByDescending != null)
        {
            query = query.OrderByDescending(specification.OrderByDescending);
        }
        
        if (specification.GroupBy != null)
        {
            query = query.GroupBy(specification.GroupBy).SelectMany(x => x);
        }
        
        if (specification.IsPagingEnabled)
        {
            query = query.Skip(specification.Skip).Take(specification.Take);
        }
        
        if (specification.MarkAsNoTracking)
        {
            query = query.AsNoTracking();
        }
        
        if (specification.IgnoreGlobalQueryFilter)
        {
            query.IgnoreQueryFilters();
        }

        
        query = specification.Includes.Aggregate(query, (current, include) => current.Include(include));
        
        query = specification.IncludeStrings.Aggregate(query, (current, include) => current.Include(include));

        return query;
    }
}