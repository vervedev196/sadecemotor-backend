using MediatR;
using Newtonsoft.Json;

namespace Social.API.Features.Comments.Delete;

public class DeletePostCommentRequest(Guid accountId, Guid postId, Guid commentId, string roleName) : IRequest
{
    public Guid AccountId { get; } = accountId;
    public Guid PostId { get; } = postId;
    public Guid CommentId { get; } = commentId;
    [JsonIgnore] public string? Role { get; set; } = roleName;
}