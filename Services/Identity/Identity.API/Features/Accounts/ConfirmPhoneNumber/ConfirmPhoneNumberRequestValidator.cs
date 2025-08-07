using FluentValidation;

namespace Identity.API.Features.Accounts.ConfirmPhoneNumber;

public class ConfirmAccountRequestValidator : AbstractValidator<ConfirmPhoneNumberRequest>
{
    public ConfirmAccountRequestValidator()
    {
        RuleFor(x => x.PhoneNumber).NotEmpty().Matches(@"^(\+[0-9]{8,20})$");
        RuleFor(request => request.Code).NotEmpty();
    }
}