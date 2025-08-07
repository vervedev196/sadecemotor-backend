using MediatR;
using Newtonsoft.Json;
using SadeceMotor.Shared.Models;

namespace Social.API.Features.Posts.Complain;

public class PostComplainRequest : IRequest<Response<PostComplainResponse>>
{
    [JsonIgnore] public Guid AccountId { get; set; }
    [JsonIgnore] public Guid PostId { get; set; }
    public string Reason { get; set; }
    [JsonIgnore] public string? CreatedBy { get; set; }
}