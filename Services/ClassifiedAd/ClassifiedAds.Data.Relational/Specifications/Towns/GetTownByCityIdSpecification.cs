using ClassifiedAds.Data.Relational.Entities;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace ClassifiedAds.Data.Relational.Specifications.Towns;

public sealed class GetTownByCityIdSpecification : BaseSpecification<Town>
{
    public GetTownByCityIdSpecification(Guid cityId, params string[] includes)
    {
        Criteria = town => town.CityId == cityId;

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}