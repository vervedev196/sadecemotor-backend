using MediatR;
using Newtonsoft.Json;

namespace Social.API.Features.Events.Close;

public class CloseEventRequest : IRequest
{
    [JsonIgnore] public Guid EventId { get; set; }
    [JsonIgnore] public Guid AccountId { get; set; }
    public string? Reason { get; set; }
    [JsonIgnore] public string? DeletedBy { get; set; }
}