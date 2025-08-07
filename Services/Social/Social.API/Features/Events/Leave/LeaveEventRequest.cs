using MediatR;

namespace Social.API.Features.Events.Leave;

public class LeaveEventRequest(Guid accountId, Guid eventId) : IRequest
{
    public Guid AccountId { get; } = accountId;
    public Guid EventId { get; } = eventId;
}