using MediatR;
using Social.API.Constants;
using Social.API.Exceptions;
using Social.Data.Relational.Enums;
using Social.Data.Relational.Interfaces;
using Social.Data.Relational.Specifications.Friendships;

namespace Social.API.Features.Friendships.Remove;

public class RemoveFriendshipRequestHandler(IFriendshipRepository friendshipRepository) : IRequestHandler<RemoveFriendshipRequest>
{
    public async Task Handle(RemoveFriendshipRequest request, CancellationToken cancellationToken)
    {
        var friendshipSpecification = new GetFriendshipByStatusSpecification(request.FromAccountId, request.ToAccountId,FriendshipStatus.Accepted);
        var friendship = friendshipRepository.Get(friendshipSpecification);
        if (friendship == null)
        {
            throw new FriendshipNotFoundException(ErrorMessages.FriendshipNotFound);
        }
        
        friendshipRepository.Remove(friendship);
        await friendshipRepository.SaveAsync(cancellationToken);
    }
}