using MediatR;

namespace Social.API.Features.Communities.Reject;

public class RejectJoinCommunityRequest : IRequest
{
    public Guid AccountId { get; set; }
    public Guid RejectAccountId { get; set; }
    public Guid CommunityId { get; set; }
}