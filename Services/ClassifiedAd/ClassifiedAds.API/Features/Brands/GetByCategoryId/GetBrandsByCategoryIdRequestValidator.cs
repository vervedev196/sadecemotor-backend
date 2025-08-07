using FluentValidation;

namespace ClassifiedAds.API.Features.Brands.GetByCategoryId;

public class GetBrandsByCategoryIdRequestValidator : AbstractValidator<GetBrandsByCategoryIdRequest>
{
    public GetBrandsByCategoryIdRequestValidator()
    {
        RuleFor(request => request.CategoryId).NotEqual(Guid.Empty);
    }
}