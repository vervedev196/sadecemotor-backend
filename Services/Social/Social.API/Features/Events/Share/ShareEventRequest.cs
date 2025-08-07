using MediatR;
using Newtonsoft.Json;
using SadeceMotor.Shared.Models;

namespace Social.API.Features.Events.Share;

public class ShareEventRequest : IRequest<Response<ShareEventResponse>>
{
    [JsonIgnore] public Guid EventId { get; set; }
    [JsonIgnore] public Guid AccountId { get; set; }
    public string? Message { get; set; }
    public List<Guid>? Communities { get; set; }
}