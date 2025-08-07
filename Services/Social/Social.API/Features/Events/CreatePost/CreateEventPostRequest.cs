using MediatR;
using Newtonsoft.Json;
using SadeceMotor.Shared.Models;

namespace Social.API.Features.Events.CreatePost;

public class CreateEventPostRequest : IRequest<Response<CreateEventPostResponse>>
{
    [JsonIgnore] public Guid EventId { get; set; }
    [JsonIgnore] public Guid AccountId { get; set; }
    public string? Content { get; set; }
    public List<string>? Medias { get; set; }
}