using Elasticsearch.Net;
using Microsoft.Extensions.Configuration;
using Nest;
using ClassifiedAds.Data.ElasticSearch.Constants;
using ClassifiedAds.Data.ElasticSearch.Entities;

namespace ClassifiedAds.Data.ElasticSearch.Abstractions;

public abstract class ElasticGenericRepository<TEntity, TKey> : IElasticGenericRepository<TEntity, TKey>
    where TEntity : BaseEntity<TKey>
{
    protected readonly ElasticClient _elasticClient;
    protected readonly string _indexName;

    protected ElasticGenericRepository(string indexName, IConfiguration configuration)
    {
        var host = new Uri(configuration["ElasticSearch:Url"]);
        var node = new SingleNodeConnectionPool(host);
        var settings = new ConnectionSettings(node);
        _elasticClient = new ElasticClient(settings);
        _indexName = indexName;
    }

    protected virtual void CheckIndex<TEntity>() where TEntity : class
    {
        var response = _elasticClient.Indices.Exists(_indexName);
        if (!response.Exists)
        {
            _elasticClient.Indices.Create(_indexName, index => index
                .Map<TEntity>(entityDescriptor => entityDescriptor.AutoMap()));
        }
    }

    public IEnumerable<TEntity> GetAll(int pageIndex = 0, int pageSize = 10)
    {
        return _elasticClient
            .Search<TEntity>(search => search.MatchAll().Index(_indexName).From(pageIndex).Size(pageSize)).Documents;
    }

    public TEntity GetById(TKey id)
    {
        var result = _elasticClient.Get<TEntity>(id.ToString(), idx => idx.Index(_indexName));
        if (!result.IsValid)
        {
            throw new Exception(result.OriginalException.Message);
        }

        return result.Source;
    }

    public IEnumerable<TEntity> Find(BaseSearchModel search)
    {
        var dynamicQuery = new List<QueryContainer>();
        foreach (var item in search.Fields)
        {
            dynamicQuery.Add(Query<TEntity>.Match(descriptor => descriptor
                .Field(new Field(item.Key.ToLower()))
                .Query(item.Value)));
        }

        var result = _elasticClient.Search<TEntity>(descriptor => descriptor
            .From(search.From)
            .Size(search.Size)
            .Index(_indexName)
            .Query(q => q.Bool(queryDescriptor => queryDescriptor.Must(dynamicQuery.ToArray()))));

        if (!result.IsValid)
        {
            throw new Exception(result.OriginalException.Message);
        }

        return result.Documents;
    }

    public TKey Create(TEntity entity)
    {
        CheckIndex<TEntity>();
        var result = _elasticClient.Index(entity, descriptor => descriptor.Index(_indexName));
        if (!result.IsValid)
        {
            throw new Exception(result.OriginalException.Message);
        }

        return entity.Id;
    }

    public void Update(TEntity entity)
    {
        CheckIndex<TEntity>();
        var result = _elasticClient.Update(new DocumentPath<TEntity>(entity), descriptor => descriptor
            .Doc(entity)
            .Index(_indexName)
            .RetryOnConflict(5)
            .DocAsUpsert().RequestConfiguration(r => r.DisableDirectStreaming()));
        if (!result.IsValid)
        {
            throw new Exception(result.OriginalException.Message);
        }
    }

    public bool Delete(TKey id)
    {
        CheckIndex<TEntity>();
        var result = _elasticClient.Delete<TEntity>(id.ToString(), idx => idx.Index(_indexName));
        if (!result.IsValid)
        {
            throw new Exception(result.OriginalException.Message);
        }

        return result.IsValid;
    }

    public int Count()
    {
        return (int)_elasticClient.Search<TEntity>(search => search.MatchAll().Index(_indexName)).Total;
    }
}