using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Storage;
using SadeceMotor.Shared.EntityFramework.Extensions;
using SadeceMotor.Shared.Interfaces;

namespace SadeceMotor.Shared.EntityFramework.Abstractions;

public abstract class GenericRepository<TDbContext, TEntity> : IGenericRepository<TEntity> 
    where TDbContext : DbContext 
    where TEntity : class, 
    IEntity
{
    protected readonly TDbContext dbContext;

    public GenericRepository(TDbContext dbContext)
    {
        this.dbContext = dbContext;
    }

    public virtual TEntity Get(ISpecification<TEntity> specification)
    {
        var result = dbContext.Set<TEntity>().Specify(specification).FirstOrDefault();
        return result;
    }

    public virtual IEnumerable<TEntity> GetAll(ISpecification<TEntity> specification)
    {
        var result = dbContext.Set<TEntity>().Specify(specification).AsEnumerable();
        return result;
    }

    public int Count(ISpecification<TEntity> specification)
    {
        var result = specification != null
            ? dbContext.Set<TEntity>().AsNoTracking().Count(specification.Criteria)
            : dbContext.Set<TEntity>().AsNoTracking().Count();
        return result;
    }

    public bool Any(ISpecification<TEntity> specification)
    {
        var result = specification != null
            ? dbContext.Set<TEntity>().AsNoTracking().Any(specification.Criteria)
            : dbContext.Set<TEntity>().AsNoTracking().Any();
        return result;
    }

    public virtual void Add(TEntity entity)
    {
        dbContext.Set<TEntity>().Add(entity);
    }

    public virtual void AddRange(IEnumerable<TEntity> entities)
    {
        dbContext.Set<TEntity>().AddRange(entities);
    }

    public virtual void Remove(TEntity entity)
    {
        dbContext.Set<TEntity>().Remove(entity);
    }

    public virtual void RemoveRange(IEnumerable<TEntity> entities)
    {
        dbContext.Set<TEntity>().RemoveRange(entities);
    }

    public virtual void Update(TEntity entity)
    {
        dbContext.Set<TEntity>().Update(entity);
    }

    public virtual async Task<int> SaveAsync(CancellationToken cancellationToken = default)
    {
        var result = await dbContext.SaveChangesAsync(cancellationToken);
        return result;
    }

    public virtual DatabaseFacade GetDatabase()
    {
        return dbContext.Database;
    }

    public IDbContextTransaction BeginTransaction()
    {
        return dbContext.Database.BeginTransaction();
    }
}