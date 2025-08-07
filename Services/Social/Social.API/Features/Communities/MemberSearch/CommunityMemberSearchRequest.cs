using MediatR;
using SadeceMotor.Shared.Models;

namespace Social.API.Features.Communities.MemberSearch;

public class CommunityMemberSearchRequest(Guid accountId, Guid communityId, string keyword) : IRequest<Response<List<CommunityMemberSearchResponse>>>
{
    public string Keyword { get; } = keyword;
    public Guid CommunityId { get; } = communityId;
    public Guid AccountId { get; } = accountId;
}