using ClassifiedAds.Data.Relational.Entities;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace ClassifiedAds.Data.Relational.Specifications.Motorcycles;

public class GetMotorcycleSlugSpecification : BaseSpecification<Motorcycle>
{
    public GetMotorcycleSlugSpecification(string slug, params string[] includes)
    {
        Criteria = motorcycle =>
            motorcycle.Slug == slug;

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}