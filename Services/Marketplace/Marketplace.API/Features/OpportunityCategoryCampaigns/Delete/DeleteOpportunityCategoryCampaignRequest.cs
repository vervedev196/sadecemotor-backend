using MediatR;
using Newtonsoft.Json;
using SadeceMotor.Shared.Interfaces;

namespace Marketplace.API.Features.OpportunityCategoryCampaigns.Delete
{
    public class DeleteOpportunityCategoryCampaignRequest(Guid opportunityCategoryCampaignId, string deletedBy) : LoggableRequest, IRequest
    {
        public Guid OpportunityCategoryCampaignId { get; } = opportunityCategoryCampaignId;
        [JsonIgnore] internal string DeletedBy { get; } = deletedBy;
    }
}
