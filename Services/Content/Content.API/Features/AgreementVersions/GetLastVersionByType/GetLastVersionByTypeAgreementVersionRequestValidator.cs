using FluentValidation;

namespace Content.API.Features.AgreementVersions.GetLastVersionByType;

public class GetLastVersionByTypeAgreementVersionRequestValidator : AbstractValidator<GetLastVersionByTypeAgreementVersionRequest>
{
    public GetLastVersionByTypeAgreementVersionRequestValidator()
    {
        RuleFor(request => request.AgreementType).IsInEnum();
    }
}