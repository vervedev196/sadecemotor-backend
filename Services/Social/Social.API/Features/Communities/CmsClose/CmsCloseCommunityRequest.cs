using MediatR;
using Newtonsoft.Json;

namespace Social.API.Features.Communities.CmsClose;

public class CmsCloseCommunityRequest : IRequest
{
    [JsonIgnore] public Guid CommunityId { get; set; }
    public string? Reason { get; set; }
    [JsonIgnore] public string? DeletedBy { get; set; }
    [JsonIgnore] public string? Role { get; set; }
}