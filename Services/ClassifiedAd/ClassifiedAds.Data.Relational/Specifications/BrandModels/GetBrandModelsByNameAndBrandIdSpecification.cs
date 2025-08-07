using ClassifiedAds.Data.Relational.Entities;
using LinqKit;
using Microsoft.EntityFrameworkCore;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace ClassifiedAds.Data.Relational.Specifications.BrandModels;

public sealed class GetBrandModelsByNameAndBrandIdSpecification:BaseSpecification<BrandModel>
{
    public GetBrandModelsByNameAndBrandIdSpecification(Guid? brandId, string? searchTerm, int pageIndex, int pageSize, params string[] includes)
    {
        Criteria = PredicateBuilder.New<BrandModel>(true);
        
        if (brandId.HasValue)
        {
            Criteria = Criteria.And(brandModel => brandModel.BrandId == brandId);
        }
        
        if (!string.IsNullOrEmpty(searchTerm))
        {
            Criteria = Criteria.And(brandModel => EF.Functions.ILike(brandModel.Name, $"%{searchTerm}%"));
        }
        
        ApplyNoTrack(true);
        ApplyOrderBy(brandModel => brandModel.Name);
        ApplyPaging(pageIndex, pageSize);
        
        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}