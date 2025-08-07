using FluentValidation;

namespace Identity.API.Features.Accounts.ChangeEmail;

public class ChangeEmailRequestValidator : AbstractValidator<ChangeEmailRequest>
{
    public ChangeEmailRequestValidator()
    {
        RuleFor(request => request.NewEmail).EmailAddress().NotNull();
    }
}