using MediatR;
using Newtonsoft.Json;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Features.AcceleratePackagePrices.GetByClassifiedAd;

public class GetByClassifiedAdIdRequest(Guid accountId, Guid classifiedAdId) : IRequest<Response<List<GetByClassifiedAdIdResponse>>>
{
    [JsonIgnore] public Guid AccountId { get;} = accountId;
    public Guid ClassifiedAdId { get;} = classifiedAdId;
}