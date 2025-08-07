using Identity.Data.ElasticSearch.Abstractions;
using Identity.Data.ElasticSearch.Entities;
using Nest;

namespace Identity.Data.ElasticSearch.Interfaces;

public interface IElasticBusinessAccountRepository:IElasticGenericRepository<BusinessAccount, Guid>
{
    Task<ISearchResponse<BusinessAccount>> Search(string keyword, int pageIndex = 0, int pageSize = 10, CancellationToken cancellationToken = default);
}