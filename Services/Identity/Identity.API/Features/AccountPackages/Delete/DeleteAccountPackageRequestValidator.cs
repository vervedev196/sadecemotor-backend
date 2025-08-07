using FluentValidation;

namespace Identity.API.Features.AccountPackages.Delete;

public class DeleteAccountPackageRequestValidator : AbstractValidator<DeleteAccountPackageRequest>
{
    public DeleteAccountPackageRequestValidator()
    {
        RuleFor(x => x.AccountId).NotEmpty();
        RuleFor(x => x.AccountPackageId).NotEmpty();
    }
}