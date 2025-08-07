using FluentValidation;

namespace Identity.API.Features.BusinessAccounts.SetStatus;

public class SetBusinessAccountStatusRequestValidator : AbstractValidator<SetBusinessAccountStatusRequest>
{
    public SetBusinessAccountStatusRequestValidator()
    {
        RuleFor(x => x.AccountId).NotEmpty();
        RuleFor(x => x.Status).IsInEnum();
    }
}