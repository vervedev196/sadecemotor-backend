using FluentValidation;

namespace ClassifiedAds.API.Features.ClassifiedAds.GetAccountClassifiedAds;

public class GetAccountClassifiedAdsRequestValidator : AbstractValidator<GetAccountClassifiedAdsRequest>
{
    public GetAccountClassifiedAdsRequestValidator()
    {
        RuleFor(x => x.AccountId).NotEmpty();
    }
}