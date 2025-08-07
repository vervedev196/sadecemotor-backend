using MediatR;

namespace Social.API.Features.Communities.KickMember;

public class KickMemberRequest(Guid accountId, Guid communityId, Guid kickAccountId) : IRequest
{
    public Guid KickAccountId { get; } = kickAccountId;
    public Guid AccountId { get; } = accountId;
    public Guid CommunityId { get; } = communityId;
}