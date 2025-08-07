using Marketplace.Data.Relational.Entities;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace Marketplace.Data.Relational.Specifications.OpportunityCategoryCampaigns
{
    public sealed class GetCampaignBySlugSpecification : BaseSpecification<OpportunityCategoryCampaign>
    {
        public GetCampaignBySlugSpecification(string opportunityCategoryCampaignSlug, params string[] includes)
        {
            Criteria = campaign => !string.IsNullOrWhiteSpace(campaign.Slug) && campaign.Slug == opportunityCategoryCampaignSlug;

            foreach (var include in includes)
            {
                AddInclude(include);
            }
        }

        public GetCampaignBySlugSpecification(Guid opportunityCategoryCampaignId, string opportunityCategoryCampaignSlug, params string[] includes)
        {
            Criteria = campaign => campaign.OpportunityCategoryCampaignId != opportunityCategoryCampaignId && !string.IsNullOrWhiteSpace(campaign.Slug) && campaign.Slug == opportunityCategoryCampaignSlug;

            foreach (var include in includes)
            {
                AddInclude(include);
            }
        }
    }
}
