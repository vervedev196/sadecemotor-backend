using MediatR;

namespace Social.API.Features.Communities.Accept;

public class AcceptJoinCommunityRequest : IRequest
{
    public Guid AccountId { get; set; }
    public Guid AcceptAccountId { get; set; } 
    public Guid CommunityId { get; set; } 
}