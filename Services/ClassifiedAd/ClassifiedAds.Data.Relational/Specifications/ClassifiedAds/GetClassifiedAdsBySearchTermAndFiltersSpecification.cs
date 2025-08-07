using ClassifiedAds.Data.Relational.Entities;
using ClassifiedAds.Data.Relational.Enums;
using LinqKit;
using Microsoft.EntityFrameworkCore;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace ClassifiedAds.Data.Relational.Specifications.ClassifiedAds;

public sealed class GetClassifiedAdsBySearchTermAndFiltersSpecification : BaseSpecification<ClassifiedAd>
{
    public GetClassifiedAdsBySearchTermAndFiltersSpecification(string? searchTerm, Guid? categoryId, Guid? brandId, Guid? modelId, Guid? cityId, Guid? townId, ClassifiedAdStatusType? classifiedAdStatusType, int pageIndex, int pageSize, params string[] includes)
    {
        Criteria = PredicateBuilder.New<ClassifiedAd>(true);
        if (!string.IsNullOrEmpty(searchTerm))
        {
            if (int.TryParse(searchTerm, out int adNumber))
            {
                Criteria = Criteria.And(ad => ad.ClassifiedAdNumber == adNumber || EF.Functions.ILike(ad.Title, $"%{searchTerm}%")
                                                                                || EF.Functions.ILike(ad.Description, $"%{searchTerm}%"));
            }
            else
            {
                Criteria = Criteria.And(ad => EF.Functions.ILike(ad.Title, $"%{searchTerm}%")
                                              || EF.Functions.ILike(ad.Description, $"%{searchTerm}%"));
            }
        }

        if (categoryId.HasValue)
            Criteria = Criteria.And(ad => ad.CategoryId == categoryId);
        if (brandId.HasValue)
            Criteria = Criteria.And(ad => ad.BrandId == brandId);
        if (modelId.HasValue)
            Criteria = Criteria.And(ad => ad.BrandModelId == modelId);
        if (cityId.HasValue)
            Criteria = Criteria.And(ad => ad.CityId == cityId);
        if (townId.HasValue)
            Criteria = Criteria.And(ad => ad.TownId == townId);
        if (classifiedAdStatusType.HasValue)
            Criteria = Criteria.And(ad => ad.Status == classifiedAdStatusType);

        ApplyPaging(pageIndex, pageSize);
        ApplyOrderByDescending(ad => ad.CreatedUtc);

        ApplyNoTrack(true);

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}