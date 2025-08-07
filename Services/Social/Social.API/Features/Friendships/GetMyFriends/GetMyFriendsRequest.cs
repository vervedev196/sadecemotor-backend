using MediatR;
using SadeceMotor.Shared.Models;

namespace Social.API.Features.Friendships.GetMyFriends;

public class GetMyFriendsRequest(Guid accountId) : IRequest<Response<List<GetMyFriendsResponse>>>
{
    public Guid AccountId { get; } = accountId;
}