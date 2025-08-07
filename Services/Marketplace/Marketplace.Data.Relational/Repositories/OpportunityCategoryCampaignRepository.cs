using Microsoft.EntityFrameworkCore;
using Marketplace.Data.Relational.Entities;
using Marketplace.Data.Relational.Enums;
using Marketplace.Data.Relational.Interfaces;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace Marketplace.Data.Relational.Repositories;

public class OpportunityCategoryCampaignRepository(ApplicationDbContext dbContext) :
    GenericRepository<ApplicationDbContext, OpportunityCategoryCampaign>(dbContext), IOpportunityCategoryCampaignRepository
{
    public async Task<List<OpportunityCategoryCampaign>> GetOpportunityCategoryCampaignByOrder(
            bool showOnHomePage,
            string? slug,
            int pageIndex,
            int pageSize,
        CancellationToken cancellationToken = default)

    {
        var opportunityCategoryCampaignByOrder = await dbContext.OpportunityCategoryCampaigns
            .Where(a =>
                   (showOnHomePage == true ? a.ShowOnHomepage == true : true) &&
                   a.StatusType == StatusType.Active &&
                   a.OpportunityCategory.StatusType == StatusType.Active &&
                   (string.IsNullOrWhiteSpace(slug) || a.OpportunityCategory.Slug == slug))

            .Include(a => a.OpportunityCategory)
            .Include(a => a.Company)
            .OrderBy(a => a.Order.Value)
            .ThenByDescending(a => a.CreatedUtc)
            .Skip(pageIndex * pageSize)
            .Take(pageSize)
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        return opportunityCategoryCampaignByOrder;
    }
}


