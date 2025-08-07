using ClassifiedAds.Data.Relational.Entities;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace ClassifiedAds.Data.Relational.Specifications.Brands;

public sealed class GetBrandByNameSpecification : BaseSpecification<Brand>
{
    public GetBrandByNameSpecification(string name, params string[] includes)
    {
        //TODO: Criteria = brand => brand.Name.Equals(name, StringComparison.CurrentCultureIgnoreCase);
        Criteria = brand => brand.Name == name;

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}