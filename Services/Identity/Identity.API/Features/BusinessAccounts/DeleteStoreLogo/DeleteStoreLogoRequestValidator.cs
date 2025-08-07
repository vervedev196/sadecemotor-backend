using FluentValidation;

namespace Identity.API.Features.BusinessAccounts.DeleteStoreLogo;

public class DeleteStoreLogoRequestValidator : AbstractValidator<DeleteStoreLogoRequest>
{
    public DeleteStoreLogoRequestValidator()
    {
        RuleFor(p => p.AccountId).NotEqual(Guid.Empty);
    }
}