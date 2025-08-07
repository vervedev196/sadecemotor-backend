using AutoMapper;
using MediatR;
using Marketplace.Data.Relational.Interfaces;
using Marketplace.Data.Relational.Specifications.OpportunityCategoryCampaigns;
using SadeceMotor.Shared.Models;

namespace Marketplace.API.Features.OpportunityCategoryCampaigns.Highlights
{
    public class GetHighlightsOpportunityCategoryCampaignsRequestHandler(
            IOpportunityCategoryCampaignRepository opportunityCategoryCampaignRepository,
            IMapper mapper) : IRequestHandler<GetHighlightsOpportunityCategoryCampaignsRequest, PagedResponse<GetHighlightsOpportunityCategoryCampaignsResponse>>
    {
        public async Task<PagedResponse<GetHighlightsOpportunityCategoryCampaignsResponse>> Handle(GetHighlightsOpportunityCategoryCampaignsRequest request, CancellationToken cancellationToken)
        {
            var pageIndex = request.PageIndex - 1;

            var opportunityCategoryCampaigns = 
                await opportunityCategoryCampaignRepository.GetOpportunityCategoryCampaignByOrder(request.ShowOnHomepage, request.Slug, pageIndex, request.PageSize, cancellationToken);

            var opportunityCategoryCampaignsSpecification = new GetAllCampaignsSpecification(request.ShowOnHomepage, request.Slug, pageIndex, request.PageSize);
            var count = opportunityCategoryCampaignRepository.Count(opportunityCategoryCampaignsSpecification);

            var result = mapper.Map<List<GetHighlightsOpportunityCategoryCampaignsResponse>>(opportunityCategoryCampaigns);
            var response = new PagedResponse<GetHighlightsOpportunityCategoryCampaignsResponse>(result, count, request.PageIndex, request.PageSize);

            return response;
        }
    }
}
