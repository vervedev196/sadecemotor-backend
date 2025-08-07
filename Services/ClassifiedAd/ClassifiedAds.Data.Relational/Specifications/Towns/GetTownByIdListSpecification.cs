using ClassifiedAds.Data.Relational.Entities;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace ClassifiedAds.Data.Relational.Specifications.Towns;

public sealed class GetTownByIdListSpecification : BaseSpecification<Town>
{
    public GetTownByIdListSpecification(List<Guid> townIds, params string[] includes)
    {
        Criteria = town => townIds.Contains(town.TownId);

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}