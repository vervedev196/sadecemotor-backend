using FluentValidation;

namespace ClassifiedAds.API.Features.AcceleratePackagePrices.GetByClassifiedAd;

public class GetByClassifiedAdIdRequestValidator : AbstractValidator<GetByClassifiedAdIdRequest>
{
    public GetByClassifiedAdIdRequestValidator()
    {
        RuleFor(x => x.AccountId).NotEmpty();
        RuleFor(x => x.ClassifiedAdId).NotEmpty();
    }
}