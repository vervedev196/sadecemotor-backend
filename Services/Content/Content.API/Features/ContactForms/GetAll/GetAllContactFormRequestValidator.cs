using FluentValidation;

namespace Content.API.Features.ContactForms.GetAll;

public class GetAllContactFormRequestValidator : AbstractValidator<GetAllContactFormRequest>
{
    public GetAllContactFormRequestValidator()
    {
        RuleFor(request => request.PageIndex).GreaterThanOrEqualTo(1);
        RuleFor(request => request.PageSize).GreaterThanOrEqualTo(1).LessThanOrEqualTo(100);
    }
}