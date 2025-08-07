using FluentValidation;

namespace Content.API.Features.ContactForms.ChangeStatus;

public class ChangeContactFormStatusRequestValidator : AbstractValidator<ChangeContactFormStatusRequest>
{
    public ChangeContactFormStatusRequestValidator()
    {
        RuleFor(p => p.Status).NotNull().IsInEnum();
    }
}