using FluentValidation;

namespace ClassifiedAds.API.Features.Brands.GetById;

public class GetBrandByIdRequestValidator : AbstractValidator<GetBrandByIdRequest>
{
    public GetBrandByIdRequestValidator()
    {
        RuleFor(request => request.BrandId).NotEqual(Guid.Empty);
    }
}