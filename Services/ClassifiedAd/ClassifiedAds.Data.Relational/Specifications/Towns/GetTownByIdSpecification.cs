using ClassifiedAds.Data.Relational.Entities;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace ClassifiedAds.Data.Relational.Specifications.Towns;

public sealed class GetTownByIdSpecification : BaseSpecification<Town>
{
    public GetTownByIdSpecification(Guid townId, params string[] includes)
    {
        Criteria = town => town.TownId == townId;

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}