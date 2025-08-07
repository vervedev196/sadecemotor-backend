using FluentValidation;

namespace Identity.API.Features.AccountPackages.Check;

public class CheckAccountPackageRequestValidator : AbstractValidator<CheckAccountPackageRequest>
{
    public CheckAccountPackageRequestValidator()
    {
        RuleFor(x => x.AccountId).NotEmpty();
        RuleFor(x => x.PackageFeatureType).IsInEnum();
    }
}