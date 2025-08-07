using ClassifiedAds.Data.Relational.Entities;
using LinqKit;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace ClassifiedAds.Data.Relational.Specifications.Motorcycles;

public sealed class GetMotorcyclesSpecification : BaseSpecification<Motorcycle>
{
    public GetMotorcyclesSpecification(List<Guid>? motorcycleIds, List<string>? motorcycleSlugs,
        params string[] includes)
    {
        Criteria = PredicateBuilder.New<Motorcycle>(true);

        if (motorcycleIds != null && motorcycleIds.Any())
        {
            Criteria = Criteria.And(m => motorcycleIds.Contains(m.MotorcycleId));
        }

        if (motorcycleSlugs != null && motorcycleSlugs.Any())
        {
            Criteria = Criteria.And(m => motorcycleSlugs.Contains(m.Slug));
        }

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }

    public GetMotorcyclesSpecification(Guid motorcycleId, params string[] includes)
    {
        Criteria = motorcycle => motorcycle.MotorcycleId == motorcycleId &&
                                 motorcycle.DeletedUtc == null;

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}