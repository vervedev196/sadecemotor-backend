using FluentValidation;

namespace ClassifiedAds.API.Features.Brands.GetFeatured;

public class GetFeaturedBrandsRequestValidator : AbstractValidator<GetFeaturedBrandsRequest>
{
    public GetFeaturedBrandsRequestValidator()
    {
        RuleFor(request => request.CategoryId).NotEqual(Guid.Empty);
    }
}