using FluentValidation;

namespace Marketplace.API.Features.OpportunityCategoryCampaigns.GetAllBySlug
{
    public class GetAllOpportunityCategoryCampaignsBySlugRequestValidator : AbstractValidator<GetAllOpportunityCategoryCampaignsBySlugRequest>
    {
        public GetAllOpportunityCategoryCampaignsBySlugRequestValidator()
        {
            RuleFor(x => x.OpportunityCategorySlug).NotEmpty();
        }
    }
}
