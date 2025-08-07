using AutoMapper;
using MediatR;
using Marketplace.API.Constants;
using Marketplace.API.Exceptions;
using Marketplace.Data.Relational.Interfaces;
using Marketplace.Data.Relational.Specifications.OpportunityCategoryCampaigns;
using SadeceMotor.Shared.Models;

namespace Marketplace.API.Features.OpportunityCategoryCampaigns.GetBySlug
{
    public class GetOpportunityCategoryCampaignBySlugRequestHandler(
        IOpportunityCategoryCampaignRepository opportunityCategoryCampaignRepository,
        IMapper mapper) : IRequestHandler<GetOpportunityCategoryCampaignBySlugRequest, Response<GetOpportunityCategoryCampaignBySlugResponse>>
    {
        public Task<Response<GetOpportunityCategoryCampaignBySlugResponse>> Handle(GetOpportunityCategoryCampaignBySlugRequest request, CancellationToken cancellationToken)
        {
            var opportunityCategoryCampaignsSpecification = new GetCampaignBySlugSpecification(request.OpportunityCategoryCampaignSlug, "OpportunityCategory", "Company");
            var opportunityCategoryCampaigns = opportunityCategoryCampaignRepository.Get(opportunityCategoryCampaignsSpecification);

            if (opportunityCategoryCampaigns == null)
            {
                throw new OpportunityCategoryCampaignNotFoundException(ErrorMessages.OpportunityCategoryCampaignNotFound);
            }

            var result = mapper.Map<GetOpportunityCategoryCampaignBySlugResponse>(opportunityCategoryCampaigns);
            var response = new Response<GetOpportunityCategoryCampaignBySlugResponse>(result);

            return Task.FromResult(response);
        }
    }
}
