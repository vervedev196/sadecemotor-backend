using FluentValidation;

namespace ClassifiedAds.API.Features.ClassifiedAds.GetClassifiedAds;

public class GetClassifiedAdsRequestValidator : AbstractValidator<GetClassifiedAdsRequest>
{
    public GetClassifiedAdsRequestValidator()
    {
        RuleFor(x => x.Filter.CategoryType).IsInEnum().NotNull().When(w => w.Filter.FilterSlug == null);
    }
}