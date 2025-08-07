using ClassifiedAds.Data.Relational.Entities;
using LinqKit;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace ClassifiedAds.Data.Relational.Specifications.Cities;

public sealed class GetAllCitiesSpecification : BaseSpecification<City>
{
    public GetAllCitiesSpecification(params string[] includes)
    {
        Criteria = PredicateBuilder.New<City>(true);
    
        ApplyNoTrack(true);
        ApplyOrderBy(city => city.Name);
        
        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}