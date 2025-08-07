using ClassifiedAds.Data.Relational.Entities;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace ClassifiedAds.Data.Relational.Specifications.BrandModels;

public sealed class GetBrandModelsByBrandIdSpecification : BaseSpecification<BrandModel>
{
    public GetBrandModelsByBrandIdSpecification(Guid brandId, params string[] includes)
    {
        Criteria = brand => brand.BrandId == brandId;
        
        ApplyNoTrack(true);
        ApplyOrderBy(model => model.Name);
        
        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}