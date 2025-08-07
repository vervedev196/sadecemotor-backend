using FluentValidation;

namespace Content.API.Features.Agreements.Create;

public class CreateAgreementRequestValidator : AbstractValidator<CreateAgreementRequest>
{
    public CreateAgreementRequestValidator()
    {
        RuleFor(request => request.AgreementType).IsInEnum();
        RuleFor(request => request.Title).NotEmpty();
    }
}