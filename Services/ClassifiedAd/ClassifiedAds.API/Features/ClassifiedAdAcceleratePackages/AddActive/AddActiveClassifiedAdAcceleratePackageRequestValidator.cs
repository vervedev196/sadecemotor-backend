using FluentValidation;

namespace ClassifiedAds.API.Features.ClassifiedAdAcceleratePackages.AddActive;

public class AddActiveClassifiedAdAcceleratePackageRequestValidator : AbstractValidator<AddActiveClassifiedAdAcceleratePackageRequest>
{
    public AddActiveClassifiedAdAcceleratePackageRequestValidator()
    {
        RuleFor(request => request.ClassifiedAdId).NotEqual(Guid.Empty);
        RuleFor(request => request.AcceleratePlace).NotNull().ForEach(f => f.IsInEnum());
        RuleFor(request => request.Period).NotNull().IsInEnum();
    }
}