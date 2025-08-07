using MediatR;

namespace Social.API.Features.Communities.Leave;

public class LeaveCommunityRequest(Guid communityId, Guid accountId) : IRequest
{
    public Guid AccountId { get; } = accountId;
    public Guid CommunityId { get; } = communityId;
}