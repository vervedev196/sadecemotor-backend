using FluentValidation;

namespace Content.API.Features.ContactForms.Create;

public class CreateContactFormRequestValidator : AbstractValidator<CreateContactFormRequest>
{
    public CreateContactFormRequestValidator()
    {
        RuleFor(p => p.Title).NotEmpty().NotNull();
        RuleFor(p => p.Description).NotEmpty().NotNull();
        RuleFor(p => p.AccountId).NotEqual(Guid.Empty).When(p => string.IsNullOrEmpty(p.Email));
        RuleFor(p => p.Email).EmailAddress().When(p => !string.IsNullOrEmpty(p.Email));
        RuleFor(p => p.Phone).Matches(@"^(\+[0-9]{8,20})$").When(p => !string.IsNullOrEmpty(p.Phone));
        RuleFor(p => p.Type).IsInEnum();
    }
}