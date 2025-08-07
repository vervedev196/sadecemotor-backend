using MediatR;

namespace Social.API.Features.Friendships.RemovePending;

public class RemovePendingFriendshipRequest(Guid fromAccountId, Guid toAccountId) : IRequest
{
    public Guid FromAccountId { get; } = fromAccountId;
    public Guid ToAccountId { get; } = toAccountId;
}