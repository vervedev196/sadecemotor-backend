using FluentValidation;

namespace Marketplace.API.Features.OpportunityCategoryCampaigns.GetAll
{
    public class GetAllOpportunityCategoryCampaignsRequestValidator : AbstractValidator<GetAllOpportunityCategoryCampaignsRequest>
    {
        public GetAllOpportunityCategoryCampaignsRequestValidator()
        {
            RuleFor(x => x.PageIndex).GreaterThanOrEqualTo(1);
            RuleFor(x => x.PageSize).GreaterThanOrEqualTo(1).LessThanOrEqualTo(100);
            RuleFor(x => x.OpportunityCategoryId).NotEqual(Guid.Empty).When(a => a.OpportunityCategoryId.HasValue);
            RuleFor(x => x.CompanyId).NotEqual(Guid.Empty).When(a => a.CompanyId.HasValue);
            RuleFor(x => x.StatusType).IsInEnum().When(a => a.StatusType.HasValue);
        }
    }
}