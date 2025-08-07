using FluentValidation;

namespace Marketplace.API.Features.OpportunityCategoryCampaigns.ChangeStatus
{
    public class ChangeStatusOpportunityCategoryCampaignRequestValidator : AbstractValidator<ChangeStatusOpportunityCategoryCampaignRequest>
    {
        public ChangeStatusOpportunityCategoryCampaignRequestValidator()
        {
            RuleFor(x => x.Id).NotEqual(Guid.Empty);
            RuleFor(x => x.StatusType).IsInEnum();
        }
    }
}
