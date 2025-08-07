using Identity.Data.ElasticSearch.Abstractions;
using Identity.Data.ElasticSearch.Entities;
using Nest;

namespace Identity.Data.ElasticSearch.Interfaces;

public interface IElasticAccountRepository : IElasticGenericRepository<Account, Guid>
{
    Task<ISearchResponse<Account>> Search(string keyword, ElasticOrderType orderType, int pageIndex = 0, int pageSize = 10, CancellationToken cancellationToken = default);
    Task<ISearchResponse<Account>> Search(string keyword, ElasticAccountType? accountType, ElasticAccountStatusType? accountStatus, ElasticGenderType? gender, List<ElasticAccountPackageType>? accountPackages, List<ElasticAcceleratePlace>? acceleratePackagesPlaces, DateTime? startDate, DateTime? endDate, int pageIndex = 0, int pageSize = 10, CancellationToken cancellationToken = default);
}