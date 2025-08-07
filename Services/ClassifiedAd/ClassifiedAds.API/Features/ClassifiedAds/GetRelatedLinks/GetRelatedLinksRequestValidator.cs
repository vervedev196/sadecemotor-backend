using FluentValidation;

namespace ClassifiedAds.API.Features.ClassifiedAds.GetRelatedLinks;

public class GetRelatedLinksRequestValidator : AbstractValidator<GetRelatedLinksRequest>
{
    public GetRelatedLinksRequestValidator()
    {
        RuleFor(x => x.BrandModelId).NotEmpty();
    }
}