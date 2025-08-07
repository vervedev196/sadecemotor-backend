using FluentValidation;

namespace Identity.API.Features.AccountPackages.Create;

public class CreateAccountPackageRequestValidator : AbstractValidator<CreateAccountPackageRequest>
{
    public CreateAccountPackageRequestValidator()
    {
        RuleFor(x => x.AccountId).NotEmpty();
        RuleFor(x => x.PackageId).NotEmpty();
    }
}