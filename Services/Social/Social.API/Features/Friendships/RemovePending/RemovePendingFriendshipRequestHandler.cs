using MediatR;
using Social.API.Constants;
using Social.API.Exceptions;
using Social.Data.Relational.Enums;
using Social.Data.Relational.Interfaces;
using Social.Data.Relational.Specifications.Friendships;

namespace Social.API.Features.Friendships.RemovePending;

public class RemovePendingFriendshipRequestHandler(IFriendshipRepository friendshipRepository) : IRequestHandler<RemovePendingFriendshipRequest>
{
    public async Task Handle(RemovePendingFriendshipRequest request, CancellationToken cancellationToken)
    {
        var friendshipSpecification = new GetFriendshipByStatusSpecification(request.FromAccountId, request.ToAccountId, FriendshipStatus.Pending);
        var friendship = friendshipRepository.Get(friendshipSpecification);
        if (friendship == null)
        {
            throw new PendingFriendshipNotFoundException(ErrorMessages.PendingFriendshipNotFound);
        }
        
        friendshipRepository.Remove(friendship);
        await friendshipRepository.SaveAsync(cancellationToken);
    }
}