using MediatR;
using Newtonsoft.Json;

namespace Social.API.Features.Communities.DeletePost;

public class DeleteCommunityPostRequest(Guid accountId, Guid communityId, Guid postId, string roleName) : IRequest
{
    public Guid AccountId { get; } = accountId;
    public Guid CommunityId { get; } = communityId;
    public Guid PostId { get; } = postId;
    [JsonIgnore] public string? Role { get; set; } = roleName;
}