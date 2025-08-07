using FluentValidation;

namespace ClassifiedAds.API.Features.ClassifiedAdAcceleratePackages.Create;

public class CreateClassifiedAdAcceleratePackageRequestValidator : AbstractValidator<CreateClassifiedAdAcceleratePackageRequest>
{
    public CreateClassifiedAdAcceleratePackageRequestValidator()
    {
        RuleFor(request => request.ClassifiedAdId).NotEqual(Guid.Empty);
        RuleFor(request => request.AcceleratePackagePriceId).NotEqual(Guid.Empty);
        RuleFor(request => request.Period).NotNull();
    }
}