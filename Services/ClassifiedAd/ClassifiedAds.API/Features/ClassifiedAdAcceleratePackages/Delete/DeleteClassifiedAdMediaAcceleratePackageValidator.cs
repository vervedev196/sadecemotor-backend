using FluentValidation;

namespace ClassifiedAds.API.Features.ClassifiedAdAcceleratePackages.Delete;

public class DeleteClassifiedAdMediaAcceleratePackageValidator : AbstractValidator<DeleteClassifiedAdAcceleratePackageRequest>
{
    public DeleteClassifiedAdMediaAcceleratePackageValidator()
    {
        RuleFor(request => request.Id).NotEqual(Guid.Empty);
    }
}