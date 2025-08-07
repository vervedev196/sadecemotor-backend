using MediatR;

namespace Social.API.Features.Events.Join;

public class JoinEventRequest(Guid accountId, Guid eventId) : IRequest
{
    public Guid AccountId { get; } = accountId;
    public Guid EventId { get; } = eventId;
}