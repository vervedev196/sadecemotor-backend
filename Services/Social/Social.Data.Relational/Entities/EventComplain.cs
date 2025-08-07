using SadeceMotor.Shared.EntityFramework.Abstractions;
using Social.Data.Relational.Enums;

namespace Social.Data.Relational.Entities;

public class EventComplain : Entity
{
    public Guid EventComplainId { get; protected set; }
    public Guid EventId { get; protected set; }
    public Guid AccountId { get; protected set; }
    public string Reason { get; protected set; }
    public ComplainStatusType Status { get; protected set; }

    public Event Event { get; protected set; }

    public EventComplain()
    {
    }

    public EventComplain(Guid eventId, Guid accountId, string reason, string createdBy)
    {
        EventComplainId = Guid.NewGuid();
        EventId = eventId;
        AccountId = accountId;
        Reason = reason;
        Status = ComplainStatusType.Waiting;

        CreatedBy = createdBy;
        CreatedUtc = DateTime.UtcNow;
    }
}