using MediatR;
using Newtonsoft.Json;

namespace ClassifiedAds.API.Features.FavoriteClassifiedAds.Delete;

public class DeleteFavoriteClassifiedAdRequest(Guid accountId, Guid classifiedAdId) : IRequest
{
    public Guid ClassifiedAdId { get; } = classifiedAdId;
    public Guid AccountId { get; } = accountId;
}