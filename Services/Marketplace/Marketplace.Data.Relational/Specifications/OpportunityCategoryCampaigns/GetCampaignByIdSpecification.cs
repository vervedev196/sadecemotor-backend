using Marketplace.Data.Relational.Entities;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace Marketplace.Data.Relational.Specifications.OpportunityCategoryCampaigns
{
    public sealed class GetCampaignByIdSpecification : BaseSpecification<OpportunityCategoryCampaign>
    {
        public GetCampaignByIdSpecification(Guid opportunityCategoryCampaignId, params string[] includes)
        {
            Criteria = campaign => campaign.OpportunityCategoryCampaignId == opportunityCategoryCampaignId;

            foreach (var include in includes)
            {
                AddInclude(include);
            }
        }
    }
}
