using FluentValidation;

namespace Identity.API.Features.Accounts.Lock;

public class AccountLockRequestValidator : AbstractValidator<AccountLockRequest>
{
    public AccountLockRequestValidator()
    {
        RuleFor(request => request.AccountId).NotEqual(Guid.Empty);
        RuleFor(request => request.EndDate).GreaterThan(DateTime.UtcNow.AddDays(-1));
    }
}