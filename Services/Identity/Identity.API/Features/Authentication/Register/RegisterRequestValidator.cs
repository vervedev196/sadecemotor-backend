using FluentValidation;

namespace Identity.API.Features.Authentication.Register;

public class RegisterRequestValidator : AbstractValidator<RegisterRequest>
{
    public RegisterRequestValidator()
    {
        RuleFor(request => request.FirstName).NotEmpty().Length(2, 50).Matches(@"^\p{L}+(?:\s\p{L}+)*$");
        RuleFor(request => request.LastName).NotEmpty().Length(2, 50).Matches(@"^\p{L}+(?:\s\p{L}+)*$");
        RuleFor(request => request.Email).EmailAddress();
        RuleFor(request => request.Phone).NotEmpty().NotNull();
        RuleFor(request => request.Agreement).Must(x => x);
    }
}