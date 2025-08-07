using MediatR;
using Newtonsoft.Json;

namespace Social.API.Features.Events.CmsClose;

public class CmsCloseEventRequest : IRequest
{
    [JsonIgnore] public Guid EventId { get; set; }
    public string? Reason { get; set; }
    [JsonIgnore] public string? DeletedBy { get; set; }
    [JsonIgnore] public string? Role { get; set; }
}