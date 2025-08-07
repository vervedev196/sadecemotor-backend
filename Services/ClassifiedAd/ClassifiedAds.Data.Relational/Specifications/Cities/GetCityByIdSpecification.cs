using ClassifiedAds.Data.Relational.Entities;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace ClassifiedAds.Data.Relational.Specifications.Cities;

public sealed class GetCityByIdSpecification : BaseSpecification<City>
{
    public GetCityByIdSpecification(Guid cityId, params string[] includes)
    {
        Criteria = city => city.CityId == cityId;

        ApplyOrderBy(city => city.Name);
        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
    
    public GetCityByIdSpecification(List<Guid> cityIds, params string[] includes)
    {
        Criteria = city => cityIds.Contains(city.CityId);

        ApplyOrderBy(city => city.Name);
        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}