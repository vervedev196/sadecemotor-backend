using MediatR;
using Newtonsoft.Json;

namespace ClassifiedAds.API.Features.BrandPools.Update;

public class UpdateBrandPoolRequest : IRequest
{
    [JsonIgnore] public Guid Id { get; set; }
    public string Name { get; set; }
}