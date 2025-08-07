using ClassifiedAds.Data.Relational.Entities;
using ClassifiedAds.Data.Relational.ValueObjects;
using ClassifiedAds.Data.Relational.Specifications.ClassifiedAds.Models;
using SadeceMotor.Shared.Interfaces;

namespace ClassifiedAds.Data.Relational.Interfaces;

public interface IClassifiedAdRepository : IGenericRepository<ClassifiedAd>
{
    List<ShowcaseGroup> GetShowcaseItemsWithGrouping();

    (List<Guid> towns, List<Guid> brands, List<Guid> models, List<Guid> vehicleTypes) GetClassifiedAdFilterValues(
        GetClassifiedAdsFilterModel filter);

    List<CustomerClassifiedAdCountGroup> GetCustomerClassifiedAdCount(List<Guid> customerIds);
    List<AnyComplaintByCustomersGroup> AnyComplaintByCustomers(List<Guid> customerIds);
    List<CategoryBrandModelLocationClassifiedAdGroup> GetCategoryBrandModelLocationClassifiedAdGroupCount(Guid? categoryId, Guid? brandId, Guid? modelId, Guid? cityId);
    Task<List<string>> GetClassifiedAdSitemapFilter(int page);
    Task<int> GetClassifiedAdSitemapFilterPageCount();
    Task<List<string>> GetClassifiedAdSitemapForDetail(int page);
    Task<Dictionary<string, List<string>>> GetClassifiedAdImageSitemapForDetail(int page);
    Task<int> GetClassifiedAdSitemapForDetailPageCount();
    Task<(int totalCount, int activeCount, int passiveCount)> GetAccountClassifiedAdCount(Guid accountId);
    Task<List<Guid>> GetActiveClassifiedAdVehicleTypes();
    public Task<List<MonthlyCountData>> GetMonthlyCountsGrouped(int year);
}