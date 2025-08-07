using MediatR;
using SadeceMotor.Shared.Models;

namespace Social.API.Features.Communities.PendingJoinRequests;

public class PendingJoinRequest(Guid communityId, Guid accountId) : IRequest<Response<List<PendingJoinResponse>>>
{
    public Guid CommunityId { get; } = communityId;
    public Guid AccountId { get; } = accountId;
}