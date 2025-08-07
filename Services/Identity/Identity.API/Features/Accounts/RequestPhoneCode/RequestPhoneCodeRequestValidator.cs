using FluentValidation;

namespace Identity.API.Features.Accounts.RequestPhoneCode;

public class RequestPhoneCodeRequestValidator : AbstractValidator<RequestPhoneCodeRequest>
{
    public RequestPhoneCodeRequestValidator()
    {
        RuleFor(x => x.PhoneNumber).NotEmpty().Matches(@"^(\+[0-9]{8,20})$");

    }
}