using FluentValidation;

namespace Marketplace.API.Features.Companies.ChangeStatus
{
    public class CompanyChangeStatusRequestValidator : AbstractValidator<CompanyChangeStatusRequest>
    {
        public CompanyChangeStatusRequestValidator()
        {
            RuleFor(x => x.CompanyId).NotEqual(Guid.Empty);
            RuleFor(x => x.StatusType).IsInEnum();
        }
    }
}
