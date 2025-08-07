using FluentValidation;

namespace Content.API.Features.ContactForms.GetById;

public class GetContactFormByIdRequestValidator : AbstractValidator<GetContactFormByIdRequest>
{
    public GetContactFormByIdRequestValidator()
    {
        RuleFor(p => p.ContactFormId).NotEqual(Guid.Empty);
    }
}