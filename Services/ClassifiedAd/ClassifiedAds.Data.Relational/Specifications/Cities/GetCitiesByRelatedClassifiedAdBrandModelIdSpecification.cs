using ClassifiedAds.Data.Relational.Entities;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace ClassifiedAds.Data.Relational.Specifications.Cities;

public sealed class GetCitiesByRelatedClassifiedAdBrandModelIdSpecification : BaseSpecification<City>
{
    public GetCitiesByRelatedClassifiedAdBrandModelIdSpecification(Guid brandModelId, params string[] includes)
    {
        Criteria = city => city.ClassifiedAds.Any(a => a.BrandModelId == brandModelId);

        ApplyNoTrack(true);
        ApplyOrderBy(city => city.Name);
        
        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}