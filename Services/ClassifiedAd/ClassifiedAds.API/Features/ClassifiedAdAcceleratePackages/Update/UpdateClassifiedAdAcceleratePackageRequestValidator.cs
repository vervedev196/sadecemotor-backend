using FluentValidation;

namespace ClassifiedAds.API.Features.ClassifiedAdAcceleratePackages.Update;

public class UpdateClassifiedAdAcceleratePackageRequestValidator : AbstractValidator<UpdateClassifiedAdAcceleratePackageRequest>
{
    public UpdateClassifiedAdAcceleratePackageRequestValidator()
    {
        RuleFor(request => request.ClassifiedAdId).NotEqual(Guid.Empty);
        RuleFor(request => request.AcceleratePlace).NotNull().ForEach(f => f.IsInEnum());
        RuleFor(request => request.Period).NotNull().IsInEnum();
    }
}