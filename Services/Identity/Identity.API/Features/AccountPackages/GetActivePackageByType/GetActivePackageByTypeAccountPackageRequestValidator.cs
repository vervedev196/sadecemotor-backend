using FluentValidation;

namespace Identity.API.Features.AccountPackages.GetActivePackageByType;

public class GetActivePackageByTypeRequestValidator : AbstractValidator<GetActivePackageByTypeRequest>
{
    public GetActivePackageByTypeRequestValidator()
    {
        RuleFor(x => x.AccountId).NotEmpty();
        RuleFor(x => x.PackageType).IsInEnum();
    }
}