using FluentValidation;

namespace Identity.API.Features.Accounts.ChangeEmailConfirmConfirm;

public class ChangeEmailConfirmRequestValidator : AbstractValidator<ChangeEmailConfirmRequest>
{
    public ChangeEmailConfirmRequestValidator()
    {
        RuleFor(request => request.NewEmail).EmailAddress();
    }
}