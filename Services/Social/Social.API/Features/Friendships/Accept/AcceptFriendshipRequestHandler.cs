using MediatR;
using Social.API.Constants;
using Social.API.Exceptions;
using Social.Data.Relational.Enums;
using Social.Data.Relational.Interfaces;
using Social.Data.Relational.Specifications.Friendships;

namespace Social.API.Features.Friendships.Accept;

public class AcceptFriendshipRequestHandler(IFriendshipRepository friendshipRepository) : IRequestHandler<AcceptFriendshipRequest>
{
    public async Task Handle(AcceptFriendshipRequest request, CancellationToken cancellationToken)
    {
        var friendshipSpecification = new GetFriendshipByStatusSpecification(request.ToAccountId, request.FromAccountId, FriendshipStatus.Pending);
        var friendship = friendshipRepository.Get(friendshipSpecification);
        if (friendship == null)
        {
            throw new FriendshipNotFoundException(ErrorMessages.FriendshipNotFound);
        }
        
        friendship.ChangeStatus(FriendshipStatus.Accepted);
        friendshipRepository.Update(friendship);
        await friendshipRepository.SaveAsync(cancellationToken);
    }
}