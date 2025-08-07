using FluentValidation;

namespace ClassifiedAds.API.Features.ClassifiedAds.Complete;

public class CompleteAdsRequestValidator : AbstractValidator<CompleteAdsRequest>
{
    public CompleteAdsRequestValidator()
    {
        RuleFor(request => request.ClassifiedAdId).NotEqual(Guid.Empty);
    }
}