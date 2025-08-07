using FluentValidation;

namespace ClassifiedAds.API.Features.ClassifiedAds.LatestDraft;

public class LatestDraftAdsRequestValidator : AbstractValidator<LatestDraftAdsRequest>
{
    public LatestDraftAdsRequestValidator()
    {
        RuleFor(request => request.AccountId).NotEqual(Guid.Empty);
    }
}