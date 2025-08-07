using FluentValidation;

namespace Identity.API.Features.Accounts.UpdateAccount;

public class UpdateAccountRequestValidator : AbstractValidator<UpdateAccountRequest>
{
    public UpdateAccountRequestValidator()
    {
        RuleFor(request => request.Id).NotEqual(Guid.Empty);
        RuleFor(request => request.FirstName).NotEmpty().Length(2, 50).Matches(@"^\p{L}+(?:\s\p{L}+)*$");
        RuleFor(request => request.LastName).NotEmpty().Length(2, 50).Matches(@"^\p{L}+(?:\s\p{L}+)*$");
        RuleFor(request => request.UserName).NotEmpty().Length(5, 40).Matches("^[a-zA-Z0-9]+$");
        RuleFor(request => request.Email).EmailAddress();
    }
}