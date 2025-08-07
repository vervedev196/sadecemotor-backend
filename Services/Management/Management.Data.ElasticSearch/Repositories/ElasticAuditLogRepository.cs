using Management.Data.ElasticSearch.Abstractions;
using Management.Data.ElasticSearch.Constants;
using Management.Data.ElasticSearch.Entities;
using Management.Data.ElasticSearch.Interfaces;
using Microsoft.Extensions.Configuration;
using Nest;

namespace Management.Data.ElasticSearch.Repositories;

public class ElasticAuditLogRepository(IConfiguration configuration)
    : ElasticGenericRepository<AuditLog, Guid>(EntityConstants.AuditLog, configuration), IElasticAuditLogRepository
{
    public async Task<ISearchResponse<AuditLog>> GetAuditLogs(int pageIndex = 0, int pageSize = 10, CancellationToken cancellationToken = default)
    {
        var response = await _elasticClient.SearchAsync<AuditLog>(search => search
            .Index(_indexName)
            .From(pageIndex * pageSize)
            .Size(pageSize)
            .Sort(sort => sort.Descending(log => log.CreatedUtc))
            .Query(query => query.MatchAll()), cancellationToken);
        return response;
    }
}