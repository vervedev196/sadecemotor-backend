using System.Linq.Expressions;
using SadeceMotor.Shared.Interfaces;

namespace SadeceMotor.Shared.EntityFramework.Abstractions;

public abstract class BaseSpecification<TEntity> : ISpecification<TEntity>
{
    protected BaseSpecification()
    {
    }

    public Expression<Func<TEntity, bool>> Criteria { get; protected set; }
    public List<Expression<Func<TEntity, object>>> Includes { get; } = new();
    public List<string> IncludeStrings { get; } = new();
    public Expression<Func<TEntity, object>> OrderBy { get; private set; }
    public Expression<Func<TEntity, object>> OrderByDescending { get; private set; }
    public Expression<Func<TEntity, object>> GroupBy { get; private set; }

    public int Take { get; private set; }
    public int Skip { get; private set; }
    public bool IsPagingEnabled { get; private set; } = false;
    public bool MarkAsNoTracking { get; private set; } = false;
    public bool IgnoreGlobalQueryFilter { get; private set; } = false;

    protected virtual void AddInclude(Expression<Func<TEntity, object>> includeExpression)
    {
        Includes.Add(includeExpression);
    }
    
    protected virtual void AddInclude(string includeString)
    {
        IncludeStrings.Add(includeString);
    }
    
    protected virtual void AddIncludeRange(IEnumerable<string> collection)
    {
        IncludeStrings.AddRange(collection);
    }

    protected virtual void ApplyPaging(int pageIndex, int pageSize)
    {
        Skip = pageIndex * pageSize;
        Take = pageSize;
        IsPagingEnabled = true;
    }
    
    protected virtual void ApplyPagingWithSkip(int pageSize, int skip)
    {
        Skip = skip;
        Take = pageSize;
        IsPagingEnabled = true;
    }

    protected virtual void ApplyOrderBy(Expression<Func<TEntity, object>> orderByExpression)
    {
        OrderBy = orderByExpression;
    }

    protected virtual void ApplyOrderByDescending(Expression<Func<TEntity, object>> orderByDescendingExpression)
    {
        OrderByDescending = orderByDescendingExpression;
    }

    protected virtual void ApplyGroupBy(Expression<Func<TEntity, object>> groupByExpression)
    {
        GroupBy = groupByExpression;
    }

    protected virtual void ApplyNoTrack(bool markAsNoTracking)
    {
        MarkAsNoTracking = markAsNoTracking;
    }
    protected virtual void IgnoreGlobalFilters()
    {
        IgnoreGlobalQueryFilter = true;
    }
}