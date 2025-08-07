using Identity.Data.ElasticSearch.Abstractions;
using Identity.Data.ElasticSearch.Constants;
using Identity.Data.ElasticSearch.Entities;
using Identity.Data.ElasticSearch.Interfaces;
using Microsoft.Extensions.Configuration;

namespace Identity.Data.ElasticSearch.Repositories;

public class ElasticAccountActionLogRepository(IConfiguration configuration)
    : ElasticGenericRepository<AccountActionLog, string>(EntityConstants.AccountActionLog, configuration),
        IElasticAccountActionLogRepository
{
    
}