using AutoMapper;
using MediatR;
using Marketplace.API.Constants;
using Marketplace.API.Exceptions;
using Marketplace.Data.Relational.Interfaces;
using Marketplace.Data.Relational.Specifications.OpportunityCategoryCampaigns;
using SadeceMotor.Shared.Models;

namespace Marketplace.API.Features.OpportunityCategoryCampaigns.GetById
{
    public class GetOpportunityCategoryCampaignByIdRequestHandler(
    IOpportunityCategoryCampaignRepository opportunityCategoryCampaignRepository,
    IMapper mapper) : IRequestHandler<GetOpportunityCategoryCampaignByIdRequest, Response<GetOpportunityCategoryCampaignByIdResponse>>
    {
        public Task<Response<GetOpportunityCategoryCampaignByIdResponse>> Handle(GetOpportunityCategoryCampaignByIdRequest request, CancellationToken cancellationToken)
        {
            var opportunityCategoryCampaignsSpecification = new GetCampaignByIdSpecification(request.OpportunityCategoryCampaignId, "OpportunityCategory", "Company");
            var opportunityCategoryCampaigns = opportunityCategoryCampaignRepository.Get(opportunityCategoryCampaignsSpecification);

            if (opportunityCategoryCampaigns == null)
            {
                throw new OpportunityCategoryCampaignNotFoundException(ErrorMessages.OpportunityCategoryCampaignNotFound);
            }

            var result = mapper.Map<GetOpportunityCategoryCampaignByIdResponse>(opportunityCategoryCampaigns);
            var response = new Response<GetOpportunityCategoryCampaignByIdResponse>(result);

            return Task.FromResult(response);
        }
    }
}
