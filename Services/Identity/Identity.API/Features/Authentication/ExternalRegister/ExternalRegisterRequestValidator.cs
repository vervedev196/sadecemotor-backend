using FluentValidation;

namespace Identity.API.Features.Authentication.ExternalRegister;

public class ExternalRegisterRequestValidator : AbstractValidator<ExternalRegisterRequest>
{
    public ExternalRegisterRequestValidator()
    {
        RuleFor(p => p.Provider).NotEmpty();
        RuleFor(p => p.IdToken).NotEmpty();
        RuleFor(p => p.PrivacyPolicyVersion).NotEmpty();
        RuleFor(request => request.Agreement).Must(x => x);
    }
}