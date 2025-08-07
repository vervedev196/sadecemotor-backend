using FluentValidation;

namespace ClassifiedAds.API.Features.BrandPools.Update;

public class UpdateBrandPoolRequestValidator : AbstractValidator<UpdateBrandPoolRequest>
{
    public UpdateBrandPoolRequestValidator()
    {
        RuleFor(request => request.Id).NotEqual(Guid.Empty);
        RuleFor(request => request.Name).NotEmpty();
    }
}