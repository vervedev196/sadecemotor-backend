using FluentValidation;

namespace ClassifiedAds.API.Features.ClassifiedAds.GetSimilarAds;

public class GetSimilarAdsRequestValidator : AbstractValidator<GetSimilarAdsRequest>
{
    public GetSimilarAdsRequestValidator()
    {
    }
}