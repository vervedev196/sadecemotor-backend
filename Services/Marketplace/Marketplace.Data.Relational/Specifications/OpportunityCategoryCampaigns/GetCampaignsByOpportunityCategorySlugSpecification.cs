using Marketplace.Data.Relational.Entities;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace Marketplace.Data.Relational.Specifications.OpportunityCategoryCampaigns
{
    public sealed class GetCampaignsByOpportunityCategorySlugSpecification : BaseSpecification<OpportunityCategoryCampaign>
    {
        public GetCampaignsByOpportunityCategorySlugSpecification(string opportunityCategorySlug, params string[] includes)
        {
            Criteria = campaign => campaign.OpportunityCategory.Slug == opportunityCategorySlug;

            foreach (var include in includes)
            {
                AddInclude(include);
            }
        }
    }
}
