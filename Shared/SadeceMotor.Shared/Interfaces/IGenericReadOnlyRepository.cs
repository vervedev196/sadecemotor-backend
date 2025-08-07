namespace SadeceMotor.Shared.Interfaces;

public interface IGenericReadOnlyRepository<TEntity> : IRepository where TEntity : class, IEntity
{
    TEntity Get(ISpecification<TEntity> specification);
    IEnumerable<TEntity> GetAll(ISpecification<TEntity> specification);
    int Count(ISpecification<TEntity> specification);
    bool Any(ISpecification<TEntity> specification);
}