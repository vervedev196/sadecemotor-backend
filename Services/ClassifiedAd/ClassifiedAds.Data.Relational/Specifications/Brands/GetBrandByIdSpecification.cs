using ClassifiedAds.Data.Relational.Entities;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace ClassifiedAds.Data.Relational.Specifications.Brands;

public sealed class GetBrandByIdSpecification : BaseSpecification<Brand>
{
    public GetBrandByIdSpecification(Guid brandId, params string[] includes)
    {
        Criteria = brand => brand.BrandId == brandId;

        ApplyOrderBy(o => o.Name);
        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
    
    public GetBrandByIdSpecification(List<Guid> brandId, params string[] includes)
    {
        Criteria = brand => brandId.Contains(brand.BrandId);

        ApplyOrderBy(o => o.Name);
        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}