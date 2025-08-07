using MediatR;

namespace Social.API.Features.Events.DismissMember;

public class DismissMemberFromEventRequest(Guid accountId, Guid eventId, Guid requestedAccountId) : IRequest
{
    public Guid AccountId { get; } = accountId;
    public Guid EventId { get; } = eventId;
    public Guid RequestedAccountId { get; } = requestedAccountId;
}