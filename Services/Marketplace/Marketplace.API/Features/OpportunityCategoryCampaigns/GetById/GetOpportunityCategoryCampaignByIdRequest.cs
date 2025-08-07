using MediatR;
using SadeceMotor.Shared.Models;

namespace Marketplace.API.Features.OpportunityCategoryCampaigns.GetById
{
    public class GetOpportunityCategoryCampaignByIdRequest(Guid opportunityCategoryCampaignId) : IRequest<Response<GetOpportunityCategoryCampaignByIdResponse>>
    {
        public Guid OpportunityCategoryCampaignId { get; } = opportunityCategoryCampaignId;
    }
}
