using MediatR;
using Newtonsoft.Json;
using SadeceMotor.Shared.Models;

namespace Social.API.Features.Posts.ShareWithDirectMessage;

public class ShareWithDirectMessageRequest : IRequest<Response<ShareWithDirectMessageResponse>>
{
    [JsonIgnore] public Guid AccountId { get; set; }
    public Guid To { get; set; }
    public string? Message { get; set; }
}