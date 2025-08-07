using MediatR;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Features.ClassifiedAds.LatestDraft;

public class LatestDraftAdsRequest(Guid accountId) : IRequest<Response<LatestDraftAdsResponse>>
{
    public Guid AccountId { get; } = accountId;
}