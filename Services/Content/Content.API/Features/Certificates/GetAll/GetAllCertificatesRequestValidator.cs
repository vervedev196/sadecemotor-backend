using FluentValidation;

namespace Content.API.Features.Certificates.GetAll;

public class GetAllCertificatesRequestValidator : AbstractValidator<GetAllCertificatesRequest>
{
    public GetAllCertificatesRequestValidator()
    {
        RuleFor(x => x.PageIndex).GreaterThan(0);
        RuleFor(x => x.PageSize).GreaterThan(0);
    }
}