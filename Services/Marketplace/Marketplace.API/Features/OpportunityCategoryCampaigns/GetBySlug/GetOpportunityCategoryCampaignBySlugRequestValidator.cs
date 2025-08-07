using FluentValidation;

namespace Marketplace.API.Features.OpportunityCategoryCampaigns.GetBySlug
{
    public class GetOpportunityCategoryCampaignBySlugRequestValidator : AbstractValidator<GetOpportunityCategoryCampaignBySlugRequest>
    {
        public GetOpportunityCategoryCampaignBySlugRequestValidator()
        {
            RuleFor(x => x.OpportunityCategoryCampaignSlug).NotEmpty();
        }
    }
}
