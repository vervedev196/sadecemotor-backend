using FluentValidation;

namespace Identity.API.Features.Accounts.ChangeName;

public class ChangeNameRequestValidator : AbstractValidator<ChangeNameRequest>
{
    public ChangeNameRequestValidator()
    {
        //regex for fullname
        RuleFor(request => request.FirstName).NotEmpty().Length(2, 50).Matches(@"^\p{L}+(?:\s\p{L}+)*$");
        RuleFor(request => request.LastName).NotEmpty().Length(2, 50).Matches(@"^\p{L}+(?:\s\p{L}+)*$");
        RuleFor(request => request.Username).NotEmpty().Length(5, 40).Matches("^[a-zA-Z0-9]+$");
    }
}