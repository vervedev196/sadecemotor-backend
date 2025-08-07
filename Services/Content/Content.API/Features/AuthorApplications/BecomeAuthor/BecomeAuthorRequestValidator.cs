using FluentValidation;

namespace Content.API.Features.AuthorApplications.BecomeAuthor;

public class BecomeAuthorRequestValidator : AbstractValidator<BecomeAuthorRequest>
{
    public BecomeAuthorRequestValidator()
    {
        RuleFor(p => p.Email).EmailAddress();
    }
}