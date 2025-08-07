using MediatR;
using Newtonsoft.Json;

namespace Social.API.Features.Communities.DeleteComment;

public class DeleteCommentRequest(Guid accountId, Guid communityId, Guid postId, Guid commentId, string roleName) : IRequest
{
    public Guid AccountId { get; } = accountId;
    public Guid CommunityId { get; } = communityId;
    public Guid PostId { get; } = postId;
    public Guid CommentId { get; } = commentId;
    [JsonIgnore] public string? Role { get; set; } = roleName;
}