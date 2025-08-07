using FluentValidation;

namespace Marketplace.API.Features.Companies.GetAll;

public class GetAllCompaniesRequestValidator : AbstractValidator<GetAllCompaniesRequest>
{
    public GetAllCompaniesRequestValidator()
    {
        RuleFor(x => x.PageIndex).GreaterThanOrEqualTo(1);
        RuleFor(x => x.PageSize).GreaterThanOrEqualTo(1).LessThanOrEqualTo(100);
    }
}