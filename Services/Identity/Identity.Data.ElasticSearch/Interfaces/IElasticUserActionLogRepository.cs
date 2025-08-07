using Identity.Data.ElasticSearch.Abstractions;
using Identity.Data.ElasticSearch.Entities;

namespace Identity.Data.ElasticSearch.Interfaces;

public interface IElasticAccountActionLogRepository : IElasticGenericRepository<AccountActionLog, string>
{
    
}