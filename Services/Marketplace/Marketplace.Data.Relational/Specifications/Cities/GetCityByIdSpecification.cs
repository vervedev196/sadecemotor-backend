using Marketplace.Data.Relational.Entities;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace Marketplace.Data.Relational.Specifications.Cities;

public class GetCityByIdSpecification : BaseSpecification<City>
{
    public GetCityByIdSpecification(Guid cityId, params string[] includes)
    {
        Criteria = city => city.CityId == cityId;

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}