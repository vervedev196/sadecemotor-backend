using MediatR;
using SadeceMotor.Shared.Extensions;
using SadeceMotor.Shared.Models;
using Social.Data.Relational.Enums;
using Social.Data.Relational.Interfaces;
using Social.Data.Relational.Specifications.Friendships;

namespace Social.API.Features.Friendships.GetMyFriends;

public class GetMyFriendsRequestHandler(IFriendshipRepository friendshipRepository) : IRequestHandler<GetMyFriendsRequest, Response<List<GetMyFriendsResponse>>>
{
    public Task<Response<List<GetMyFriendsResponse>>> Handle(GetMyFriendsRequest request, CancellationToken cancellationToken)
    {
        var friendsSpecification = new GetMyFriendshipSpecification(request.AccountId, FriendshipStatus.Accepted);
        var friends = friendshipRepository.GetAll(friendsSpecification);

        var result = new List<GetMyFriendsResponse>();
        foreach (var friend in friends)
        {
            result.Add(friend.FromAccountId == request.AccountId
                ? new GetMyFriendsResponse(friend.ToAccountId, friend.ToFullName, friend.ToProfilePicture.ToAbsoluteUrl(), friend.ToUserName, friend.Status)
                : new GetMyFriendsResponse(friend.FromAccountId, friend.FromFullName, friend.FromProfilePicture.ToAbsoluteUrl(), friend.FromUserName, friend.Status));
        }
        
        var response = new Response<List<GetMyFriendsResponse>>(result);

        return Task.FromResult(response);
    }
}