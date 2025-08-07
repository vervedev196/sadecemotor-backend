using AutoMapper;
using MediatR;
using Marketplace.Data.Relational.Interfaces;
using Marketplace.Data.Relational.Specifications.OpportunityCategoryCampaigns;
using SadeceMotor.Shared.Models;

namespace Marketplace.API.Features.OpportunityCategoryCampaigns.GetAllBySlug
{
    public class GetAllOpportunityCategoryCampaignsBySlugRequestHandler(
    IOpportunityCategoryCampaignRepository opportunityCategoryCampaignRepository,
    IMapper mapper) : IRequestHandler<GetAllOpportunityCategoryCampaignsBySlugRequest, Response<List<GetAllOpportunityCategoryCampaignsBySlugResponse>>>
    {
        public Task<Response<List<GetAllOpportunityCategoryCampaignsBySlugResponse>>> Handle(GetAllOpportunityCategoryCampaignsBySlugRequest request, CancellationToken cancellationToken)
        {
            var opportunityCategoryCampaignsSpecification = new GetCampaignsByOpportunityCategorySlugSpecification(request.OpportunityCategorySlug, "OpportunityCategory", "Company");
            var opportunityCategoryCampaigns = opportunityCategoryCampaignRepository.GetAll(opportunityCategoryCampaignsSpecification);

            var result = mapper.Map<List<GetAllOpportunityCategoryCampaignsBySlugResponse>>(opportunityCategoryCampaigns);
            var response = new Response<List<GetAllOpportunityCategoryCampaignsBySlugResponse>>(result);

            return Task.FromResult(response);
        }
    }
}
