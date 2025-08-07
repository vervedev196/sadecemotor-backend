using Marketplace.Data.Relational.Entities;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace Marketplace.Data.Relational.Specifications.Towns;

public sealed class GetTownsByCityIdSpecification : BaseSpecification<Town>
{
    public GetTownsByCityIdSpecification(Guid cityId, params string[] includes)
    {
        Criteria = town => town.CityId == cityId;

        ApplyNoTrack(true);
        ApplyOrderBy(o => o.Name);

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}