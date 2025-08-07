using MediatR;

namespace Social.API.Features.Friendships.Accept;

public class AcceptFriendshipRequest(Guid fromAccountId, Guid toAccountId) : IRequest
{
    public Guid FromAccountId { get; } = fromAccountId;
    public Guid ToAccountId { get; } = toAccountId;
}