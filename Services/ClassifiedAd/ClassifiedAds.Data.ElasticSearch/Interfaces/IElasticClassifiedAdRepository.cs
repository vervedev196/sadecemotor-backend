using ClassifiedAds.Data.ElasticSearch.Abstractions;
using Nest;
using ClassifiedAds.Data.ElasticSearch.Entities;
using ClassifiedAds.Data.Relational.Enums;
using ClassifiedAds.Data.Relational.Specifications.ClassifiedAds.Models;
using SadeceMotor.Shared.Enums;

namespace ClassifiedAds.Data.ElasticSearch.Interfaces;

public interface IElasticClassifiedAdRepository : IElasticGenericRepository<ClassifiedAd, Guid>
{
    Task<ISearchResponse<ClassifiedAd>> SearchBasic(string keyword,
        CancellationToken cancellationToken = default);

    Task<ISearchResponse<ClassifiedAd>> GetByStatus(ElasticClassifiedAdStatusType status,
        int pageIndex = 0, int pageSize = 10, CancellationToken cancellationToken = default);

    Task<ISearchResponse<ClassifiedAd>> Search(string keyword,
        CancellationToken cancellationToken = default);

    Task<ISearchResponse<ClassifiedAd>> Search(string keyword, int pageIndex = 0, int pageSize = 10,
        CancellationToken cancellationToken = default);

    Task<ISearchResponse<ClassifiedAd>> Filter(string keyword, int pageIndex = 0, int pageSize = 10,
        CancellationToken cancellationToken = default);

    Task<ISearchResponse<ClassifiedAd>> Search(string? keyword, Guid? categoryId, ElasticCategoryType? categoryType,
        Guid? brandId, Guid? modelId, Guid? cityId, Guid? townId, ElasticClassifiedAdStatusType? classifiedAdStatus,
        DateTime? startDate, DateTime? endDate, List<ElasticAcceleratePlace>? acceleratePlaces, List<Guid>? customerId,
        int pageIndex = 0, int pageSize = 10, CancellationToken cancellationToken = default);

    Task<ISearchResponse<ClassifiedAd>> Filter(GetClassifiedAdsFilterModel filter, int from,
        int size, ElasticAcceleratePlace? acceleratePlace, List<Guid> excludeIds);

    Task<ISearchResponse<ClassifiedAd>> GetShowcase(bool isShowcaseEnabled, Guid? vehicleTYpeId, int size, List<Guid>? excludeIds = null);

    Task<ISearchResponse<ClassifiedAd>> GetByDate(DateTime dateTime, int pageSize = 10, CancellationToken cancellationToken = default);

    Task<ISearchResponse<ClassifiedAd>> GetShowcaseList(CategoryType? categoryType, Guid? requestCityId,
        Guid? requestTownId, int? dateRangeByDay, bool? onlyNewListings, Guid? individualSellerTypeId, Guid? individualSellerValueId, ClassifiedAdFilterOrder? orderBy, int pageIndex, int pageSize);

    Task<ISearchResponse<ClassifiedAd>> GetActiveBrands(Guid requestCategoryId,
        CancellationToken cancellationToken = default);

    Task<ISearchResponse<ClassifiedAd>> GetActiveBrandModels(Guid brandId, CancellationToken cancellationToken = default);

    Task<ISearchResponse<ClassifiedAd>> GetActiveBrandModelCities(Guid brandId, Guid? brandModelId,
        CancellationToken cancellationToken = default);

    Task<ISearchResponse<ClassifiedAd>> GetAcceleratedClassifiedAdsByDate(DateTime dateTime, ElasticAcceleratePlace acceleratePlace,  GetClassifiedAdsFilterModel filter, int pageIndex = 0, int pageSize = 10, CancellationToken cancellationToken = default);
    
    Task<ISearchResponse<ClassifiedAd>> GetAcceleratedClassifiedAdsForDiscovery(int pageIndex = 0, int pageSize = 10, CancellationToken cancellationToken = default);
}