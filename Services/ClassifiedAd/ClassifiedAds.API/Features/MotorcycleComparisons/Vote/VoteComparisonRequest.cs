using MediatR;
using Newtonsoft.Json;

namespace ClassifiedAds.API.Features.MotorcycleComparisons.Vote;

public class VoteComparisonRequest : IRequest
{
    [JsonIgnore] public Guid MotorcycleComparisonId { get; set; }
    public Guid MotorcycleId { get; set; }
    [JsonIgnore] public Guid VotingId { get; set; }
    [JsonIgnore] public string ModifiedBy { get; set; }
}