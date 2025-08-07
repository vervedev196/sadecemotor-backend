using System.Linq.Expressions;
using ClassifiedAds.Data.Relational.Entities;
using ClassifiedAds.Data.Relational.Interfaces;
using ClassifiedAds.Data.Relational.ValueObjects;
using ClassifiedAds.Data.Relational.Enums;
using ClassifiedAds.Data.Relational.Specifications.ClassifiedAds.Models;
using LinqKit;
using Microsoft.EntityFrameworkCore;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace ClassifiedAds.Data.Relational.Repositories;

public class ClassifiedAdRepository(ApplicationDbContext dbContext)
    : GenericRepository<ApplicationDbContext, ClassifiedAd>(dbContext), IClassifiedAdRepository
{
    public List<ShowcaseGroup> GetShowcaseItemsWithGrouping()
    {
        return dbContext.ClassifiedAds.Include(i => i.BrandModel).OrderByDescending(o => o.CreatedUtc)
            .GroupBy(g => g.BrandModel.VehicleTypeId).Select(s => new ShowcaseGroup(s.Key, s.Take(15)))
            .ToList();
    }

    public (List<Guid> towns, List<Guid> brands, List<Guid> models, List<Guid> vehicleTypes)
        GetClassifiedAdFilterValues(
            GetClassifiedAdsFilterModel filter)
    {
        var query = dbContext.ClassifiedAds.Where(w => w.Status == ClassifiedAdStatusType.Active);

        if (!string.IsNullOrEmpty(filter.SearchTerm))
        {
            query = query.Where(ad => EF.Functions.ILike(ad.Title, $"%{filter.SearchTerm}%")
                                      || EF.Functions.ILike(ad.Description, $"%{filter.SearchTerm}%"));
        }

        if (filter is { AcceleratePlace: not null })
        {
            query = query.Where(ad =>
                ad.AdAcceleratePackages.Any(w =>
                    w.EndDate >= DateTime.UtcNow && w.AcceleratePlace == filter.AcceleratePlace));
        }

        if (filter is { CategoryId: not null })
        {
            query = query.Where(ad => ad.CategoryId == filter.CategoryId);
        }

        if (filter is { BrandIds.Count: > 0 })
        {
            query = query.Where(ad => filter.BrandIds.Contains(ad.BrandId.Value));
        }

        if (filter is { BrandModelIds.Count: > 0 })
        {
            query = query.Where(ad => filter.BrandModelIds.Contains(ad.BrandModelId.Value));
        }

        if (filter is { VehicleTypeIds.Count: > 0 })
        {
            query = query.Where(ad => filter.VehicleTypeIds.Contains(ad.BrandModel.VehicleTypeId));
        }

        if (filter is { CityIds.Count: > 0 })
        {
            query = query.Where(ad => filter.CityIds.Contains(ad.CityId.Value));
        }

        if (filter is { TownIds.Count: > 0 })
        {
            query = query.Where(ad => filter.TownIds.Contains(ad.TownId.Value));
        }

        if (filter is { MinPrice: not null })
        {
            query = query.Where(ad => ad.Price.Amount >= filter.MinPrice);
        }

        query = MetadataQuery(filter, query);

        var townAndModels = query.Select(s => new
        {
            s.TownId, s.BrandModelId, BrandModel = s.BrandModel, s.BrandId
        }).ToList();

        var towns = townAndModels.Where(w => w.TownId != null).Select(s => s.TownId.Value).ToList();
        var brands = townAndModels.Where(w => w.BrandId != null).Select(s => s.BrandId.Value).ToList();
        var models = townAndModels.Where(w => w.BrandModelId != null).Select(s => s.BrandModelId.Value).ToList();
        var vehicleTypes = townAndModels.Where(w => w.BrandModel != null).Select(s => s.BrandModel.VehicleTypeId)
            .ToList();
        return (towns, brands, models, vehicleTypes);
    }

    private static IQueryable<ClassifiedAd> MetadataQuery(GetClassifiedAdsFilterModel filter,
        IQueryable<ClassifiedAd> query)
    {
        if (filter.MetadataFilters is { Count: > 0 })
        {
            Expression<Func<ClassifiedAd, bool>> predicate = a => true;
            foreach (var f in filter.MetadataFilters)
            {
                if (f is { MetadataValueIds: not null, NumericMinValue: null, NumericMaxValue: null })
                {
                    predicate = predicate.And(ad => ad.Metadata.Any(a => a.MetadataTypeId == f.MetadataTypeId
                                                                         && a.MetadataValueId != null &&
                                                                         f.MetadataValueIds.Contains(a.MetadataValueId
                                                                             .Value)));
                }
                else if (f is { NumericMinValue: not null, NumericMaxValue: null })
                {
                    predicate = predicate.And(ad => ad.Metadata.Any(a => a.MetadataTypeId == f.MetadataTypeId
                                                                         && Convert.ToInt32(a.Text) >=
                                                                         f.NumericMinValue));
                }
                else if (f is { NumericMinValue: null, NumericMaxValue: not null })
                {
                    predicate = predicate.And(ad => ad.Metadata.Any(a => a.MetadataTypeId == f.MetadataTypeId
                                                                         && Convert.ToInt32(a.Text) <=
                                                                         f.NumericMaxValue.Value));
                }
                else if (f is { NumericMinValue: not null, NumericMaxValue: not null })
                {
                    predicate = predicate.And(ad => ad.Metadata.Any(a => a.MetadataTypeId == f.MetadataTypeId
                                                                         && Convert.ToInt32(a.Text) >=
                                                                         f.NumericMinValue &&
                                                                         Convert.ToInt32(a.Text) <=
                                                                         f.NumericMaxValue.Value));
                }
            }

            query = query.Where(predicate);
        }

        return query;
    }

    public List<CustomerClassifiedAdCountGroup> GetCustomerClassifiedAdCount(List<Guid> customerIds)
    {
        var query = dbContext.ClassifiedAds.Where(w =>
            customerIds.Contains(w.CustomerId) && w.Status == ClassifiedAdStatusType.Active);
        var response = query.GroupBy(classifiedAd => classifiedAd.CustomerId)
            .Select(s => new CustomerClassifiedAdCountGroup(s.Key, s.Count())).ToList();
        return response;
    }

    public List<AnyComplaintByCustomersGroup> AnyComplaintByCustomers(List<Guid> customerIds)
    {
        var query = dbContext.ClassifiedAdComplaints.Where(w => customerIds.Contains(w.ClassifiedAd.CustomerId));
        var response = query.GroupBy(g => g.ClassifiedAd.CustomerId)
            .Select(s => new AnyComplaintByCustomersGroup(s.Key, s.Any())).ToList();
        return response;
    }

    public List<CategoryBrandModelLocationClassifiedAdGroup> GetCategoryBrandModelLocationClassifiedAdGroupCount(
        Guid? categoryId, Guid? brandId, Guid? modelId, Guid? cityId)
    {
        Expression<Func<ClassifiedAd, bool>>? expr = PredicateBuilder.New<ClassifiedAd>(true);
        var original = expr;
        if (categoryId.HasValue)
            expr = expr.And(x => x.CategoryId == categoryId);
        if (brandId.HasValue)
            expr = expr.And(x => x.BrandId == brandId);
        if (modelId.HasValue)
            expr = expr.And(x => x.BrandModelId == modelId);
        if (cityId.HasValue)
            expr = expr.And(x => x.CityId == cityId);

        return dbContext.ClassifiedAds.Where(expr)
            .GroupBy(classifiedAd => new
            {
                CategoryName = classifiedAd.Category.Name, BrandName = classifiedAd.Brand.Name,
                ModelName = classifiedAd.BrandModel.Name, CityName = classifiedAd.City.Name
            })
            .Select(s => new CategoryBrandModelLocationClassifiedAdGroup(s.Count(), s.Key.CategoryName, s.Key.BrandName,
                s.Key.ModelName, s.Key.CityName) { })
            .ToList();
    }

    public async Task<List<string>> GetClassifiedAdSitemapFilter(int page)
    {
        var data = dbContext.ClassifiedAds
            .Include(i => i.Category).ThenInclude(ti => ti.ParentCategory)
            .Include(i => i.Brand)
            .Include(i => i.BrandModel)
            .Where(w => w.Status == ClassifiedAdStatusType.Active)
            .Select(s => new
            {
                ParentCategorySlug = s.Category.ParentCategory != null ? s.Category.ParentCategory.Slug : null,
                CategorySlug = s.Category.Slug,
                BrandSlug = s.Brand.Slug,
                ModelSlug = s.BrandModel.Slug
            })
            .Skip((page - 1) * 10_000)
            .Take(10_000)
            .Distinct()
            .ToList();

        List<string> result = new();

         
        if (page == 1)
        {
            var categoryData = data.Select(s => $"{s.ParentCategorySlug ?? s.CategorySlug}").Distinct().ToList();
            result.AddRange(categoryData);
        }
        
        var brandData = data.Select(s => $"{s.ParentCategorySlug ?? s.CategorySlug}/{s.BrandSlug}-{s.CategorySlug}").Distinct().ToList();
        result.AddRange(brandData);
        
        var brandModelData = data.Where(w => w.ModelSlug != null)
            .Select(s => $"{s.ParentCategorySlug ?? s.CategorySlug}/{s.BrandSlug}-{s.ModelSlug}-{s.CategorySlug}")
            .ToList();
        result.AddRange(brandModelData);
        
        return result;
    }

    public async Task<int> GetClassifiedAdSitemapFilterPageCount()
    {
        var data = await dbContext.ClassifiedAds
            .Include(i => i.Category)
            .Include(i => i.Brand)
            .Include(i => i.BrandModel)
            .Where(w => w.Status == ClassifiedAdStatusType.Active)
            .Select(s => new
            {
                CategorySlug = s.Category.Slug,
                BrandSlug = s.Brand.Slug,
                ModelSlug = s.BrandModel.Slug
            })
            .Distinct()
            .CountAsync();

        return (data / 10_000) + (data % 10_000 == 0 ? 0 : 1);
    }

    public async Task<List<string>> GetClassifiedAdSitemapForDetail(int page)
    {
        var data = await dbContext.ClassifiedAds
            .Include(i => i.Category)
            .Include(i => i.Brand)
            .Include(i => i.BrandModel)
            .Where(w => w.Status == ClassifiedAdStatusType.Active)
            .Select(s => new
            {
                CategorySlug = s.Category.Slug,
                BrandSlug = s.Brand.Slug,
                ModelSlug = s.BrandModel.Slug,
                Slug = s.Slug,
                s.ClassifiedAdNumber
            })
            .Skip((page - 1) * 10_000)
            .Take(10_000)
            .ToListAsync();

        var result = data.Select(s =>
                s.ModelSlug != null
                    ? $"{s.BrandSlug}-{s.CategorySlug}-{s.ModelSlug}-{s.Slug}-{s.ClassifiedAdNumber}"
                    : $"{s.BrandSlug}-{s.CategorySlug}-{s.Slug}-{s.ClassifiedAdNumber}")
            .ToList();

        return result;
    }

    public async Task<Dictionary<string, List<string>>> GetClassifiedAdImageSitemapForDetail(int page)
    {
        var data = await dbContext.ClassifiedAds
            .Include(i => i.Category)
            .Include(i => i.Brand)
            .Include(i => i.BrandModel)
            .Include(i => i.Media)
            .Where(w => w.Status == ClassifiedAdStatusType.Active)
            .OrderByDescending(o => o.PublicationEndDate)
            .Select(s => new
            {
                CategorySlug = s.Category.Slug,
                BrandSlug = s.Brand.Slug,
                ModelSlug = s.BrandModel.Slug,
                s.Slug,
                s.ClassifiedAdNumber,
                Media = s.Media.Where(w => w.MediaType == ClassifiedAdMediaType.Image),
                s.PublicationEndDate
            })
            .Skip((page - 1) * 10_000)
            .Take(10_000)
            .ToListAsync();

        var result = data.Where(w => w.Media.Any()).ToDictionary(s =>
                s.ModelSlug != null
                    ? $"{s.BrandSlug}-{s.CategorySlug}-{s.ModelSlug}-{s.Slug}-{s.ClassifiedAdNumber}"
                    : $"{s.BrandSlug}-{s.CategorySlug}-{s.Slug}-{s.ClassifiedAdNumber}",
            s => s.Media.Select(m => m.Url).ToList());

        return result;
    }

    public async Task<int> GetClassifiedAdSitemapForDetailPageCount()
    {
        var data = await dbContext.ClassifiedAds
            .Include(i => i.Category)
            .Include(i => i.Brand)
            .Include(i => i.BrandModel)
            .CountAsync(w => w.Status == ClassifiedAdStatusType.Active);

        return (data / 10_000) + (data % 10_000 == 0 ? 0 : 1);
    }

    //TODO: This method must be implemented in the elastic search layer.
    public async Task<(int totalCount, int activeCount, int passiveCount)> GetAccountClassifiedAdCount(Guid accountId)
    {
        var totalCount = await dbContext.ClassifiedAds.CountAsync(w => w.CustomerId == accountId);
        var activeCount = await dbContext.ClassifiedAds.CountAsync(w =>
            w.CustomerId == accountId && w.Status == ClassifiedAdStatusType.Active && w.DeletedUtc == null);
        var passiveCount = await dbContext.ClassifiedAds.CountAsync(w => w.CustomerId == accountId &&
                                                                         (w.Status == ClassifiedAdStatusType.Passive
                                                                          || w.Status == ClassifiedAdStatusType
                                                                              .PendingReview
                                                                          || w.Status == ClassifiedAdStatusType.Rejected
                                                                          || w.Status == ClassifiedAdStatusType.Ended));
        return (totalCount, activeCount, passiveCount);
    }

    public async Task<List<Guid>> GetActiveClassifiedAdVehicleTypes()
    {
        var activeBrandModels =
            await dbContext.ClassifiedAds
                .Where(w => w.Status == ClassifiedAdStatusType.Active
                            && w.BrandModelId != null).Select(s => s.BrandModelId)
                .Distinct().ToListAsync();
        var activeVehicleTypeIds = dbContext.BrandModels.Where(w => activeBrandModels.Contains(w.BrandModelId))
            .Select(s => s.VehicleTypeId).Distinct().ToList();

        return activeVehicleTypeIds;
    }

    public async Task<List<MonthlyCountData>> GetMonthlyCountsGrouped(int year)
    {
        return await dbContext.ClassifiedAds
            .IgnoreQueryFilters()
            .Where(a => a.CreatedUtc.Year == year)
            .GroupBy(a => new { Month = a.CreatedUtc.Month })
            .Select(g => new MonthlyCountData(g.Key.Month, g.Count()))
            .ToListAsync();
    }
}