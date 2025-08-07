using MediatR;

namespace Social.API.Features.Friendships.Remove;

public class RemoveFriendshipRequest(Guid fromAccountId, Guid toAccountId) : IRequest
{
    public Guid FromAccountId { get; } = fromAccountId;
    public Guid ToAccountId { get; } = toAccountId;
}