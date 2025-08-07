using ClassifiedAds.Data.Relational.Entities;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace ClassifiedAds.Data.Relational.Specifications.BrandModels;

public sealed class GetBrandModelByNameSpecification: BaseSpecification<BrandModel>
{
    public GetBrandModelByNameSpecification(string name, params string[] includes)
    {
        Criteria = model => model.Name.Equals(name, StringComparison.CurrentCultureIgnoreCase); 

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}