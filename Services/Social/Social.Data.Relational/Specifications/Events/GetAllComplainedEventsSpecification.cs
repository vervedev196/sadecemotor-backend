using LinqKit;
using SadeceMotor.Shared.EntityFramework.Abstractions;
using Social.Data.Relational.Entities;

namespace Social.Data.Relational.Specifications.Events;

public sealed class GetAllComplainedEventsSpecification : BaseSpecification<EventComplain>
{
    public GetAllComplainedEventsSpecification(Guid? eventId, int pageIndex, int pageSize, params string[] includes)
    {
        Criteria = PredicateBuilder.New<EventComplain>(true);

        if (eventId.HasValue)
        {
            Criteria = Criteria.And(eventComplain => eventComplain.EventId == eventId.Value);
        }


        ApplyNoTrack(true);
        ApplyOrderByDescending(p => p.CreatedUtc);
        ApplyPaging(pageIndex, pageSize);
        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}