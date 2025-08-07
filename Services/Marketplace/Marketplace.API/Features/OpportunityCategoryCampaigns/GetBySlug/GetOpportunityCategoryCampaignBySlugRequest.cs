using MediatR;
using SadeceMotor.Shared.Models;

namespace Marketplace.API.Features.OpportunityCategoryCampaigns.GetBySlug
{
    public class GetOpportunityCategoryCampaignBySlugRequest(string opportunityCategoryCampaignSlug) : IRequest<Response<GetOpportunityCategoryCampaignBySlugResponse>>
    {
        public string OpportunityCategoryCampaignSlug { get; } = opportunityCategoryCampaignSlug;
    }
}
