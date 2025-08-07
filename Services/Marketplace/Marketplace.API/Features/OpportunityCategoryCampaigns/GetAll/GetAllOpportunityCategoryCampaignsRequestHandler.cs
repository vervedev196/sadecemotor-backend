using AutoMapper;
using MediatR;
using Marketplace.Data.Relational.Interfaces;
using Marketplace.Data.Relational.Specifications.OpportunityCategoryCampaigns;
using SadeceMotor.Shared.Models;

namespace Marketplace.API.Features.OpportunityCategoryCampaigns.GetAll
{
    public class GetAllOpportunityCategoryCampaignsRequestHandler(
        IOpportunityCategoryCampaignRepository opportunityCategoryCampaignRepository,
        IMapper mapper)
        : IRequestHandler<GetAllOpportunityCategoryCampaignsRequest,
            PagedResponse<GetAllOpportunityCategoryCampaignsResponse>>
    {
        public Task<PagedResponse<GetAllOpportunityCategoryCampaignsResponse>> Handle(
            GetAllOpportunityCategoryCampaignsRequest request, CancellationToken cancellationToken)
        {
            var opportunityCategoryCampaignsSpecification = new GetAllCampaignsSpecification(request.SearchTerm, request.CompanyId, request.OpportunityCategoryId, request.StartDate, request.EndDate, request.StatusType, request.PageIndex - 1, request.PageSize,
                "OpportunityCategory", "Company");
            var opportunityCategoryCampaigns =
                opportunityCategoryCampaignRepository.GetAll(opportunityCategoryCampaignsSpecification);
            var count = opportunityCategoryCampaignRepository.Count(opportunityCategoryCampaignsSpecification);

            var result = mapper.Map<List<GetAllOpportunityCategoryCampaignsResponse>>(opportunityCategoryCampaigns);
            var response =
                new PagedResponse<GetAllOpportunityCategoryCampaignsResponse>(result, count, request.PageIndex,
                    request.PageSize);

            return Task.FromResult(response);
        }
    }
}