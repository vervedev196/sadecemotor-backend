using MediatR;
using Newtonsoft.Json;

namespace Social.API.Features.Communities.Close;

public class CloseCommunityRequest : IRequest
{
    [JsonIgnore] public Guid CommunityId { get; set; }
    [JsonIgnore] public Guid AccountId { get; set; }
    public string? Reason { get; set; }
    [JsonIgnore] public string? DeletedBy { get; set; }
}