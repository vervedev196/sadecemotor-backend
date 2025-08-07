using FluentValidation;

namespace Identity.API.Features.Accounts.Unlock;

public class AccountUnlockRequestValidator : AbstractValidator<AccountUnlockRequest>
{
    public AccountUnlockRequestValidator()
    {
        RuleFor(request => request.AccountId).NotEqual(Guid.Empty);
    }
}