using Marketplace.Data.Relational.Entities;
using SadeceMotor.Shared.Interfaces;

namespace Marketplace.Data.Relational.Interfaces
{
    public interface IOpportunityCategoryCampaignRepository : IGenericRepository<OpportunityCategoryCampaign>
    {
        Task<List<OpportunityCategoryCampaign>> GetOpportunityCategoryCampaignByOrder(
            bool showOnHomePage, 
            string? slug,
            int pageIndex,
            int pageSize,
            CancellationToken cancellationToken = default);
    }
}
