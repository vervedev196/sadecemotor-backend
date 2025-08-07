using MediatR;
using Newtonsoft.Json;

namespace Social.API.Features.Communities.Join;

public class JoinCommunityRequest : IRequest
{
    [JsonIgnore] public Guid AccountId { get; set; }
    [JsonIgnore] public Guid CommunityId { get; set; }
}