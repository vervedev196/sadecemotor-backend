using MediatR;
using Newtonsoft.Json;

namespace Social.API.Features.Communities.ChangeDescription;

public class ChangeDescriptionRequest : IRequest
{
    [JsonIgnore] public Guid AccountId { get; set; }
    [JsonIgnore] public Guid CommunityId { get; set; }
    public string Description { get; set; }
    [JsonIgnore] public string? ModifiedBy { get; set; }
}