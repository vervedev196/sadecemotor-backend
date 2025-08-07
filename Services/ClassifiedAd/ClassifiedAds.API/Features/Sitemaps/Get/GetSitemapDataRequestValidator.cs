using FluentValidation;

namespace ClassifiedAds.API.Features.Sitemaps.Get;

public class GetSitemapDataRequestValidator : AbstractValidator<GetSitemapDataRequest>
{
    public GetSitemapDataRequestValidator()
    {
        RuleFor(x => x.Module).IsInEnum();
    }
}