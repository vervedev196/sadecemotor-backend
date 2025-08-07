using FluentValidation;

namespace Identity.API.Features.Authentication.ConfirmAccount;

public class ConfirmAccountRequestValidator : AbstractValidator<ConfirmAccountRequest>
{
    public ConfirmAccountRequestValidator()
    {
        RuleFor(request => request.Email).EmailAddress();
        RuleFor(request => request.Code).NotEmpty();
    }
}