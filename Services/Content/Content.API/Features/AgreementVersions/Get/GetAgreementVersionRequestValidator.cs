using FluentValidation;

namespace Content.API.Features.AgreementVersions.Get;

public class GetAgreementVersionRequestValidator : AbstractValidator<GetAgreementVersionRequest>
{
    public GetAgreementVersionRequestValidator()
    {
        RuleFor(request => request.AgreementVersionId).NotEmpty().NotEqual(Guid.Empty);
    }
}