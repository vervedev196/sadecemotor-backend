using FluentValidation;

namespace Content.API.Features.Certificates.AccountCertificates;

public class GetAccountCertificatesRequestValidator : AbstractValidator<GetAccountCertificatesRequest>
{
    public GetAccountCertificatesRequestValidator()
    {
        RuleFor(x => x.AccountId).NotEmpty();
    }
}