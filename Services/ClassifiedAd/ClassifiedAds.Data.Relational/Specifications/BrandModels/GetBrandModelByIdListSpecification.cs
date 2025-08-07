using ClassifiedAds.Data.Relational.Entities;
using LinqKit;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace ClassifiedAds.Data.Relational.Specifications.BrandModels;

public sealed class GetBrandModelByIdListSpecification: BaseSpecification<BrandModel>
{
    public GetBrandModelByIdListSpecification(Guid? categoryId, List<Guid> brandModelIds,
        params string[] includes)
    {
        Criteria = model => brandModelIds.Contains(model.BrandModelId);

        if (categoryId != null)
        {
            Criteria = Criteria.And(a => a.Brand.CategoryId == categoryId);
        }

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}