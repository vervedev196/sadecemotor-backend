using FluentValidation;

namespace ClassifiedAds.API.Features.Brands.Delete;

public class DeleteBrandRequestValidator : AbstractValidator<DeleteBrandRequest>
{
    public DeleteBrandRequestValidator()
    {
        RuleFor(request => request.Id).NotEqual(Guid.Empty);
    }
}