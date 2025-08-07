using FluentValidation;

namespace ClassifiedAds.API.Features.Brands.Create;

public class CreateBrandRequestValidator : AbstractValidator<CreateBrandRequest>
{
    public CreateBrandRequestValidator()
    {
        RuleFor(request => request.Name).NotEmpty();
        RuleFor(request => request.CategoryId).NotEmpty().NotEqual(Guid.Empty);
    }
}