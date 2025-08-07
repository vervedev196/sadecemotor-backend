using SadeceMotor.Shared.EntityFramework.Abstractions;
using Social.Data.Relational.Entities;

namespace Social.Data.Relational.Specifications.Events;

public sealed class GetEventComplainSpecification : BaseSpecification<EventComplain>
{
    public GetEventComplainSpecification(Guid eventId, string reason, string createdBy, params string[] includes)
    {
        Criteria = complaint => complaint.EventId == eventId && 
                                            complaint.Reason == reason && 
                                            complaint.CreatedBy == createdBy;

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}