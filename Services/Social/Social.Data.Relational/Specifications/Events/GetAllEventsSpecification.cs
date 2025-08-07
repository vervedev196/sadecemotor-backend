using LinqKit;
using SadeceMotor.Shared.EntityFramework.Abstractions;
using Social.Data.Relational.Entities;

namespace Social.Data.Relational.Specifications.Events;

public sealed class GetAllEventsSpecification : BaseSpecification<Event>
{
    public GetAllEventsSpecification(params string[] includes)
    {
        Criteria = PredicateBuilder.New<Event>(true);
        ApplyOrderByDescending(community => community.CreatedUtc);
        ApplyNoTrack(true);

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}