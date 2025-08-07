using LinqKit;
using Microsoft.EntityFrameworkCore;
using Marketplace.Data.Relational.Entities;
using Marketplace.Data.Relational.Enums;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace Marketplace.Data.Relational.Specifications.OpportunityCategoryCampaigns
{
    public sealed class GetAllCampaignsSpecification : BaseSpecification<OpportunityCategoryCampaign>
    {
        public GetAllCampaignsSpecification(string? searchTern, Guid? companyId, Guid? opportunityCategoryId,
            DateTime? startDate, DateTime? endDate, StatusType? statusType, int pageIndex, int pageSize,
            params string[] includes)
        {
            Criteria = PredicateBuilder.New<OpportunityCategoryCampaign>(true);

            if (!string.IsNullOrEmpty(searchTern))
            {
                Criteria = Criteria.And(opportunityCategoryCampaign =>
                    EF.Functions.ILike(opportunityCategoryCampaign.Title, $"%{searchTern}%"));
            }

            if (companyId.HasValue)
            {
                Criteria = Criteria.And(opportunityCategoryCampaign =>
                    opportunityCategoryCampaign.CompanyId == companyId.Value);
            }

            if (opportunityCategoryId.HasValue)
            {
                Criteria = Criteria.And(opportunityCategoryCampaign =>
                    opportunityCategoryCampaign.OpportunityCategoryId == opportunityCategoryId.Value);
            }

            if (startDate.HasValue)
            {
                Criteria = Criteria.And(opportunityCategoryCampaign => opportunityCategoryCampaign.StartDate.HasValue &&
                                                                       opportunityCategoryCampaign.StartDate >=
                                                                       startDate);
            }

            if (endDate.HasValue)
            {
                Criteria = Criteria.And(opportunityCategoryCampaign => opportunityCategoryCampaign.EndDate.HasValue &&
                                                                       opportunityCategoryCampaign.EndDate <= endDate);
            }

            if (statusType.HasValue)
            {
                Criteria = Criteria.And(opportunityCategoryCampaign =>
                    opportunityCategoryCampaign.StatusType == statusType);
            }

            ApplyOrderBy(opportunityCategoryCampaign => opportunityCategoryCampaign.Title);
            ApplyPaging(pageIndex, pageSize);

            foreach (var include in includes)
            {
                AddInclude(include);
            }
        }

        public GetAllCampaignsSpecification(bool showOnHomePage, string? slug, int pageIndex = 0, int pageSize = 12,
            params string[] includes)
        {
            Criteria = campaign => campaign.StatusType == StatusType.Active &&
                                   campaign.OpportunityCategory.StatusType == StatusType.Active;

            if (showOnHomePage)
            {
                Criteria = Criteria.And(a => a.ShowOnHomepage == true);
            }

            if (!string.IsNullOrWhiteSpace(slug))
            {
                Criteria = Criteria.And(a => a.OpportunityCategory.Slug == slug.Trim());
            }

            ApplyNoTrack(true);

            ApplyPaging(pageIndex, pageSize);

            foreach (var include in includes)
            {
                AddInclude(include);
            }
        }
    }
}