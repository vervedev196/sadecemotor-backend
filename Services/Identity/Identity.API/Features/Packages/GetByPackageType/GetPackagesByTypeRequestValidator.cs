using FluentValidation;

namespace Identity.API.Features.Packages.GetByPackageType;

public class GetPackagesByTypeRequestValidator : AbstractValidator<GetPackagesByTypeRequest>
{
    public GetPackagesByTypeRequestValidator()
    {
        RuleFor(x => x.PackageType).IsInEnum();
    }
}