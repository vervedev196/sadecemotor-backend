using FluentValidation;

namespace Marketplace.API.Features.OpportunityCategoryCampaigns.Delete
{
    public class DeleteOpportunityCategoryCampaignRequestValidator : AbstractValidator<DeleteOpportunityCategoryCampaignRequest>
    {
        public DeleteOpportunityCategoryCampaignRequestValidator()
        {
            RuleFor(x => x.OpportunityCategoryCampaignId).NotEqual(Guid.Empty);
        }
    }
}
