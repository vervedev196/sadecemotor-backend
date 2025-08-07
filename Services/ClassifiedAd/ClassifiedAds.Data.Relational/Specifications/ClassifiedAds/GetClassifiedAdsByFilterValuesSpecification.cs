using ClassifiedAds.Data.Relational.Entities;
using ClassifiedAds.Data.Relational.Enums;
using ClassifiedAds.Data.Relational.Specifications.ClassifiedAds.Models;
using LinqKit;
using Microsoft.EntityFrameworkCore;
using SadeceMotor.Shared.EntityFramework.Abstractions;
using SadeceMotor.Shared.Enums;

namespace ClassifiedAds.Data.Relational.Specifications.ClassifiedAds;

public sealed class GetClassifiedAdsByFilterValuesSpecification : BaseSpecification<ClassifiedAd>
{
    public GetClassifiedAdsByFilterValuesSpecification(GetClassifiedAdsFilterModel filter,
        List<Guid> showInListMetadataTypeIds, int pageIndex, int pageSize,
        int skipCount, AcceleratePlace acceleratePlace, bool getByAcceleratePlace, params string[] includes)
    {
        Criteria = ad => ad.Category.CategoryType == filter.CategoryType && ad.Status == ClassifiedAdStatusType.Active;

        if (!string.IsNullOrEmpty(filter.SearchTerm))
        {
            Criteria = Criteria.And(ad => EF.Functions.ILike(ad.Title, $"%{filter.SearchTerm}%")
                                          || EF.Functions.ILike(ad.Description, $"%{filter.SearchTerm}%"));
        }

        PrepareConditions(filter);

        if (getByAcceleratePlace)
        {
            Criteria = Criteria.And(ad =>
                ad.AdAcceleratePackages.Any(a =>
                    a.AcceleratePlace == acceleratePlace && a.EndDate >= DateTime.UtcNow &&
                    a.Status == ClassifiedAdAcceleratePackageStatus.Active));
        }
        else
        {
            Criteria = Criteria.And(ad =>
                !ad.AdAcceleratePackages.Any(a =>
                    a.AcceleratePlace == acceleratePlace && a.EndDate >= DateTime.UtcNow &&
                    a.Status == ClassifiedAdAcceleratePackageStatus.Active));
        }

        ApplyOrder(filter);

        if (skipCount > 0)
        {
            ApplyPagingWithSkip(pageSize, skipCount);
        }
        else
        {
            ApplyPaging(pageIndex, pageSize);
        }

        AddInclude(i => i.Metadata.Where(w => showInListMetadataTypeIds.Contains(w.MetadataTypeId.Value)));
        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }

    public GetClassifiedAdsByFilterValuesSpecification(GetClassifiedAdsFilterModel filter,
        AcceleratePlace? acceleratePlace,
        params string[] includes)
    {
        Criteria = ad => ad.Category.CategoryType == filter.CategoryType && ad.Status == ClassifiedAdStatusType.Active;

        PrepareConditions(filter);

        if (acceleratePlace != null)
        {
            Criteria = Criteria.And(ad =>
                ad.AdAcceleratePackages.Any(a =>
                    a.AcceleratePlace == acceleratePlace && a.EndDate >= DateTime.UtcNow &&
                    a.Status == ClassifiedAdAcceleratePackageStatus.Active));
        }

        ApplyOrder(filter);

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }

    private void ApplyOrder(GetClassifiedAdsFilterModel filter)
    {
        switch (filter.OrderBy)
        {
            case ClassifiedAdFilterOrder.DateDesc:
                ApplyOrderByDescending(o => o.ApprovedAt);
                break;
            case ClassifiedAdFilterOrder.DateAsc:
                ApplyOrderBy(o => o.ApprovedAt);
                break;
            case ClassifiedAdFilterOrder.PriceDesc:
                ApplyOrderByDescending(o => o.Price.Amount);
                break;
            case ClassifiedAdFilterOrder.PriceAsc:
                ApplyOrderBy(o => o.Price.Amount);
                break;
            case ClassifiedAdFilterOrder.KilometerDesc:
                ApplyOrderByDescending(o =>
                    Convert.ToInt32(o.Metadata.FirstOrDefault(w =>
                        w.Type.MetadataTypeConfig.ConstantType == MetadataConstantType.Kilometer).Text));
                break;
            case ClassifiedAdFilterOrder.KilometerAsc:
                ApplyOrderBy(o =>
                    Convert.ToInt32(o.Metadata.FirstOrDefault(w =>
                        w.Type.MetadataTypeConfig.ConstantType == MetadataConstantType.Kilometer).Text));
                break;
            case ClassifiedAdFilterOrder.YearDesc:
                ApplyOrderByDescending(o =>
                    Convert.ToInt32(o.Metadata.FirstOrDefault(w =>
                        w.Type.MetadataTypeConfig.ConstantType == MetadataConstantType.Year).Text));
                break;
            case ClassifiedAdFilterOrder.YearAsc:
                ApplyOrderBy(o =>
                    Convert.ToInt32(o.Metadata.FirstOrDefault(w =>
                        w.Type.MetadataTypeConfig.ConstantType == MetadataConstantType.Year).Text));
                break;
            default:
                ApplyOrderByDescending(o => o.ApprovedAt);
                break;
        }
    }

    private void PrepareConditions(GetClassifiedAdsFilterModel filter)
    {
        if (filter is { SearchTerm: not null })
        {
            Criteria = Criteria.And(ad => EF.Functions.ILike(ad.Title, $"%{filter.SearchTerm}%")
                                          || EF.Functions.ILike(ad.Description, $"%{filter.SearchTerm}%"));
        }

        if (filter is { CategoryId: not null })
        {
            Criteria = Criteria.And(ad => ad.CategoryId == filter.CategoryId);
        }

        if (filter is { AcceleratePlace: not null })
        {
            Criteria = Criteria.And(ad =>
                ad.AdAcceleratePackages.Any(w =>
                    w.EndDate >= DateTime.UtcNow && w.AcceleratePlace == filter.AcceleratePlace));
        }

        if (filter is { BrandIds.Count: > 0 })
        {
            Criteria = Criteria.And(ad => filter.BrandIds.Contains(ad.BrandId.Value));
        }

        if (filter is { BrandModelIds.Count: > 0 })
        {
            Criteria = Criteria.And(ad => filter.BrandModelIds.Contains(ad.BrandModelId.Value));
        }

        if (filter is { VehicleTypeIds.Count: > 0 })
        {
            Criteria = Criteria.And(ad => filter.VehicleTypeIds.Contains(ad.BrandModel.VehicleTypeId));
        }

        if (filter is { CityIds.Count: > 0 })
            Criteria = Criteria.And(ad => filter.CityIds.Contains(ad.CityId.Value));

        if (filter is { TownIds.Count: > 0 })
            Criteria = Criteria.And(ad => filter.TownIds.Contains(ad.TownId.Value));

        if (filter is { MinPrice: not null })
            Criteria = Criteria.And(ad => ad.Price.Amount >= filter.MinPrice);

        if (filter is { MaxPrice: not null })
            Criteria = Criteria.And(ad => ad.Price.Amount <= filter.MaxPrice);

        PrepareMetadataConditions(filter);

        PrepareMediaConditions(filter);
    }

    private void PrepareMediaConditions(GetClassifiedAdsFilterModel filter)
    {
        if (filter is { HasImage: true })
        {
            Criteria = Criteria.And(ad => ad.Media.Any(m => m.MediaType == ClassifiedAdMediaType.Image));
        }

        if (filter is { HasVideo: true })
        {
            Criteria = Criteria.And(ad => ad.Media.Any(m => m.MediaType == ClassifiedAdMediaType.Video));
        }

        if (filter is { HasEngineVideo: true })
        {
            Criteria = Criteria.And(ad => ad.Media.Any(m => m.MediaType == ClassifiedAdMediaType.EngineVideo));
        }
    }

    private void PrepareMetadataConditions(GetClassifiedAdsFilterModel filter)
    {
        if (filter.MetadataFilters is { Count: > 0 })
        {
            foreach (var f in filter.MetadataFilters)
            {
                if (f is { MetadataValueIds: not null, NumericMinValue: null, NumericMaxValue: null })
                {
                    Criteria = Criteria.And(ad => ad.Metadata.Any(a => a.MetadataTypeId == f.MetadataTypeId
                                                                       && a.MetadataValueId != null &&
                                                                       f.MetadataValueIds.Contains(a.MetadataValueId
                                                                           .Value)));
                }
                else if (f is { NumericMinValue: not null, NumericMaxValue: null })
                {
                    Criteria = Criteria.And(ad => ad.Metadata.Any(a => a.MetadataTypeId == f.MetadataTypeId
                                                                       && Convert.ToInt32(a.Text) >=
                                                                       f.NumericMinValue));
                }
                else if (f is { NumericMinValue: null, NumericMaxValue: not null })
                {
                    Criteria = Criteria.And(ad => ad.Metadata.Any(a => a.MetadataTypeId == f.MetadataTypeId
                                                                       && Convert.ToInt32(a.Text) <=
                                                                       f.NumericMaxValue.Value));
                }
                else if (f is { NumericMinValue: not null, NumericMaxValue: not null })
                {
                    Criteria = Criteria.And(ad => ad.Metadata.Any(a => a.MetadataTypeId == f.MetadataTypeId
                                                                       && Convert.ToInt32(a.Text) >=
                                                                       f.NumericMinValue &&
                                                                       Convert.ToInt32(a.Text) <=
                                                                       f.NumericMaxValue.Value));
                }
            }
        }
    }
}