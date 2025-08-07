using FluentValidation;

namespace ClassifiedAds.API.Features.ClassifiedAds.FeedClassifiedAdIdElasticSearchData;

public class FeedClassifiedAdIdElasticSearchDataRequestValidator : AbstractValidator<FeedClassifiedAdIdElasticSearchDataRequest>
{
    public FeedClassifiedAdIdElasticSearchDataRequestValidator()
    {
        RuleFor(request => request.ClassifiedAdId).NotEqual(Guid.Empty);
    }
}