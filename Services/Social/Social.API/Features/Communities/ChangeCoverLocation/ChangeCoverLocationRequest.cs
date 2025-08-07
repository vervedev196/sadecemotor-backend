using MediatR;
using Newtonsoft.Json;
using Social.Data.Relational.ValueObjects;

namespace Social.API.Features.Communities.ChangeCoverLocation;

public class ChangeCoverLocationRequest : IRequest
{
    [JsonIgnore] public Guid AccountId { get; set; }
    [JsonIgnore] public Guid CommunityId { get; set; }
    public ImagePosition ImagePosition { get; set; }
    [JsonIgnore] public string? ModifiedBy { get; set; }
}