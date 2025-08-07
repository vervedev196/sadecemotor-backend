using MediatR;
using SadeceMotor.Shared.Models;

namespace Marketplace.API.Features.OpportunityCategoryCampaigns.Highlights
{
    public class GetHighlightsOpportunityCategoryCampaignsRequest : IRequest<PagedResponse<GetHighlightsOpportunityCategoryCampaignsResponse>>
    {
        private bool showOnHomepage;
        public bool ShowOnHomepage
        {
            get => showOnHomepage;
            set
            {
                showOnHomepage = value;
                PageIndex = showOnHomepage ? 1 : 0;
                PageSize = showOnHomepage ? 12 : 0;
            }
        }

        public string? Slug { get; set; }
        public int PageIndex { get; set; }
        public int PageSize { get; set; }
    }
}
