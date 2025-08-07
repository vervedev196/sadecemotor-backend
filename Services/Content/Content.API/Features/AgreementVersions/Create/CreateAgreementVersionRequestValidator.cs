using FluentValidation;

namespace Content.API.Features.AgreementVersions.Create;

public class CreateAgreementVersionRequestValidator : AbstractValidator<CreateAgreementVersionRequest>
{
    public CreateAgreementVersionRequestValidator()
    {
        RuleFor(request => request.Content).NotEmpty();
        RuleFor(request => request.AgreementType).IsInEnum();
        RuleFor(request => request.Status).IsInEnum();
    }
}