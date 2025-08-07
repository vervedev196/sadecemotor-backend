using MediatR;
using SadeceMotor.Shared.Models;

namespace Social.API.Features.Friendships.PendingRequests;

public class GetPendingFriendshipRequest(Guid accountId) : IRequest<Response<List<GetPendingFriendshipResponse>>>
{
    public Guid AccountId { get; } = accountId;
}