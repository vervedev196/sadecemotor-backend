using FluentValidation;

namespace Content.API.Features.Newsletters.Subscribe;

public class SubscribeToNewletterRequestValidator : AbstractValidator<SubscribeToNewletterRequest>
{
    public SubscribeToNewletterRequestValidator()
    {
        RuleFor(p => p.Email).EmailAddress();
        RuleFor(request => request.ModuleType).IsInEnum();
    }
}