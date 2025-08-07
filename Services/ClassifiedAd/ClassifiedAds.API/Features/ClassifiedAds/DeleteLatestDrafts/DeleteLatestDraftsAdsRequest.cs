using MediatR;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Features.ClassifiedAds.DeleteLatestDrafts;

public class DeleteLatestDraftAdsRequest(Guid accountId, string modifiedBy) : IRequest
{
    public Guid AccountId { get; } = accountId;
    public string ModifiedBy { get; } = modifiedBy;
}