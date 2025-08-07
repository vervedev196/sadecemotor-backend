using FluentValidation;

namespace Content.API.Features.AuthorApplications.ChangeStatus;

public class ChangeBecomeAuthorRequestValidator : AbstractValidator<ChangeBecomeAuthorStatus>
{
    public ChangeBecomeAuthorRequestValidator()
    {
        RuleFor(p => p.Email).EmailAddress();
        RuleFor(p => p.Status).IsInEnum();
    }
}