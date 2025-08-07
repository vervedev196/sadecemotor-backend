using MediatR;
using Newtonsoft.Json;
using SadeceMotor.Shared.Models;

namespace Social.API.Features.Posts.GetById;

public class GetPostByIdRequest(Guid accountId, Guid postId, string roleName) : IRequest<Response<GetPostByIdResponse>>
{
    public Guid AccountId { get; } = accountId;
    public Guid PostId { get; } = postId;
    [JsonIgnore] public string? Role { get; set; } = roleName;
}