using SadeceMotor.Shared.EntityFramework.Abstractions;
using Social.Data.Relational.Entities;

namespace Social.Data.Relational.Specifications.Events;

public sealed class GetEventByIdSpecification : BaseSpecification<Event>
{
    public GetEventByIdSpecification(Guid eventId, params string[] includes)
    {
        Criteria = @event => @event.EventId == eventId;
        
        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}