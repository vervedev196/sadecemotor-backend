using MediatR;

namespace Social.API.Features.Events.DislikePost;

public class DislikeEventPostRequest(Guid accountId, Guid eventId, Guid eventPostId) : IRequest
{
    public Guid AccountId { get; } = accountId;
    public Guid EventId { get; } = eventId;
    public Guid EventPostId { get; } = eventPostId;
}