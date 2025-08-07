using Management.Data.ElasticSearch.Abstractions;
using Management.Data.ElasticSearch.Entities;
using Nest;

namespace Management.Data.ElasticSearch.Interfaces;

public interface IElasticAuditLogRepository : IElasticGenericRepository<AuditLog, Guid>
{
    Task<ISearchResponse<AuditLog>> GetAuditLogs(int pageIndex = 0, int pageSize = 10, CancellationToken cancellationToken = default);
}