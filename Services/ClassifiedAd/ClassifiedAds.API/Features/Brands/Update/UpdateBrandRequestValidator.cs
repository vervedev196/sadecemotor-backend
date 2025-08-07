using FluentValidation;

namespace ClassifiedAds.API.Features.Brands.Update;

public class UpdateBrandRequestValidator : AbstractValidator<UpdateBrandRequest>
{
    public UpdateBrandRequestValidator()
    {
        RuleFor(request => request.Name).NotEmpty();
    }
}