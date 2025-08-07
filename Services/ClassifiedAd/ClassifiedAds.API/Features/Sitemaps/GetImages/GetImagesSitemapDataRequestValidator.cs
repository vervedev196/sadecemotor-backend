using FluentValidation;

namespace ClassifiedAds.API.Features.Sitemaps.GetImages;

public class GetImagesSitemapDataRequestValidator : AbstractValidator<GetImagesSitemapDataRequest>
{
    public GetImagesSitemapDataRequestValidator()
    {
        RuleFor(x => x.Module).IsInEnum();
    }
}