using ClassifiedAds.Data.Relational.Enums;
using MediatR;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace ClassifiedAds.API.Features.ClassifiedAds.FeedClassifiedAdIdElasticSearchData;

public class FeedClassifiedAdIdElasticSearchDataRequest(Guid classifiedAdId) : IRequest
{
    public Guid ClassifiedAdId { get; set; } = classifiedAdId;
}