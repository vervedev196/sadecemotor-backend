using ClassifiedAds.Data.Relational.Entities;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace ClassifiedAds.Data.Relational.Specifications.BrandModels;

public sealed class GetBrandModelByIdSpecification: BaseSpecification<BrandModel>
{
    public GetBrandModelByIdSpecification(Guid brandModelId, params string[] includes)
    {
        Criteria = model => model.BrandModelId == brandModelId;

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
    
    public GetBrandModelByIdSpecification(List<Guid> brandModelIds, params string[] includes)
    {
        Criteria = model => brandModelIds.Contains(model.BrandModelId);

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}