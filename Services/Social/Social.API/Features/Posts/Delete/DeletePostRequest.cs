using MediatR;
using Newtonsoft.Json;

namespace Social.API.Features.Posts.Delete;

public class DeletePostRequest(Guid accountId, Guid postId, string roleName) : IRequest
{
    public Guid AccountId { get; } = accountId;
    public Guid PostId { get; } = postId;
    [JsonIgnore] public string? Role { get; set; } = roleName;
}