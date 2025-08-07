using FluentValidation;

namespace ClassifiedAds.API.Features.MotorcycleComparisons.GetComparisonBrandModels;

public class GetComparisonBrandModelsByBrandIdRequestValidator : AbstractValidator<GetComparisonBrandModelsByBrandIdRequest>
{
    public GetComparisonBrandModelsByBrandIdRequestValidator()
    {
        RuleFor(request => request.BrandId).NotEqual(Guid.Empty);
    }
}