using SadeceMotor.Shared.EntityFramework.Abstractions;
using Social.Data.Relational.Entities;

namespace Social.Data.Relational.Specifications.Events;

public sealed class GetEventByAccountIdSpecification : BaseSpecification<Event>
{
    public GetEventByAccountIdSpecification(Guid accountId, params string[] includes)
    {
        Criteria = @event => @event.OwnerId == accountId;
        
        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}