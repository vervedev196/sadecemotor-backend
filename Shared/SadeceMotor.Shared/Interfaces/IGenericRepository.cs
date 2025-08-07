namespace SadeceMotor.Shared.Interfaces;

public interface IGenericRepository<TEntity> : IGenericReadOnlyRepository<TEntity> where TEntity : class, IEntity
{
    void Add(TEntity entity);
    void AddRange(IEnumerable<TEntity> entities);
    void Remove(TEntity entity);
    void RemoveRange(IEnumerable<TEntity> entities);
    void Update(TEntity entity);
    Task<int> SaveAsync(CancellationToken cancellationToken = default);
}