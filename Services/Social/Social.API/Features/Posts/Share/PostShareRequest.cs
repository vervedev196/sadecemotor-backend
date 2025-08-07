using MediatR;
using Newtonsoft.Json;
using SadeceMotor.Shared.Models;

namespace Social.API.Features.Posts.Share;

public class PostShareRequest : IRequest<Response<PostShareResponse>>
{
    [JsonIgnore] public Guid AccountId { get; set; }
    [JsonIgnore] public string? CreatedBy { get; set; }
    [JsonIgnore] public Guid PostId { get; set; }
    public string Content { get; set; }
    public List<Guid>? Communities { get; set; }
}