using FluentValidation;

namespace Content.API.Features.Newsletters.Unsubscribe;

public class UnsubscribeFromNewletterRequestValidator : AbstractValidator<UnsubscribeFromNewletterRequest>
{
    public UnsubscribeFromNewletterRequestValidator()
    {
        RuleFor(p => p.Email).EmailAddress();
        RuleFor(p => p.ModuleType).IsInEnum();
    }
}