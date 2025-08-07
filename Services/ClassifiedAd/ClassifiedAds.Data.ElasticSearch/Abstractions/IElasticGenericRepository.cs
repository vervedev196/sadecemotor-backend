namespace ClassifiedAds.Data.ElasticSearch.Abstractions;

public interface IElasticGenericRepository<TEntity, TKey> : IRepository
    where TEntity : BaseEntity<TKey>
{
    IEnumerable<TEntity> GetAll(int pageIndex = 0, int pageSize = 10);
    TEntity GetById(TKey id);
    IEnumerable<TEntity> Find(BaseSearchModel search);
    TKey Create(TEntity entity);
    void Update(TEntity entity);
    bool Delete(TKey id);
    int Count();
}