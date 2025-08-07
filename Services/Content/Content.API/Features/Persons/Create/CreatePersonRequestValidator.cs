using FluentValidation;

namespace Content.API.Features.Persons.Create;

public class CreatePersonRequestValidator : AbstractValidator<CreatePersonRequest>
{
    public CreatePersonRequestValidator()
    {
        RuleFor(p => p.Title).NotEmpty().NotNull();
        RuleFor(p => p.Name).NotEmpty().NotNull();
        RuleFor(p => p.Surname).NotEmpty().NotNull();
        RuleFor(p => p.PhoneNumber).NotEmpty().Matches(@"^(\+[0-9]{8,20})$")
            .When(p => !string.IsNullOrEmpty(p.PhoneNumber));
        RuleFor(p => p.Email).EmailAddress().When(p => !string.IsNullOrEmpty(p.Email));
    }
}