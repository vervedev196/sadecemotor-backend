using MediatR;
using SadeceMotor.Shared.Models;

namespace Marketplace.API.Features.OpportunityCategoryCampaigns.GetAllBySlug
{
    public class GetAllOpportunityCategoryCampaignsBySlugRequest(string opportunityCategorySlug) : IRequest<Response<List<GetAllOpportunityCategoryCampaignsBySlugResponse>>>
    {
        public string OpportunityCategorySlug { get; } = opportunityCategorySlug;
    }
}
