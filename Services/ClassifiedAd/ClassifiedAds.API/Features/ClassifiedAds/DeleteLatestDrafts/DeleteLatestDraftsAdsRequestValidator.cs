using FluentValidation;

namespace ClassifiedAds.API.Features.ClassifiedAds.DeleteLatestDrafts;

public class DeleteLatestDraftAdsRequestValidator : AbstractValidator<DeleteLatestDraftAdsRequest>
{
    public DeleteLatestDraftAdsRequestValidator()
    {
        RuleFor(request => request.AccountId).NotEqual(Guid.Empty);
    }
}