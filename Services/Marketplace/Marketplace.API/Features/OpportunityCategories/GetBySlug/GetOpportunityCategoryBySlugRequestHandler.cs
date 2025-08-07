using AutoMapper;
using MediatR;
using Marketplace.API.Constants;
using Marketplace.API.Exceptions;
using Marketplace.Data.Relational.Interfaces;
using Marketplace.Data.Relational.Specifications.OpportunityCategories;
using SadeceMotor.Shared.Models;

namespace Marketplace.API.Features.OpportunityCategories.GetBySlug
{
    public class GetOpportunityCategoryBySlugRequestHandler(
        IOpportunityCategoryRepository opportunityCategoryRepository,
        IMapper mapper) : IRequestHandler<GetOpportunityCategoryBySlugRequest, Response<GetOpportunityCategoryBySlugResponse>>
    {
        public Task<Response<GetOpportunityCategoryBySlugResponse>> Handle(GetOpportunityCategoryBySlugRequest request, CancellationToken cancellationToken)
        {
            var opportunityCategorySpecification = new GetOpportunityCategoryBySlugSpecification(request.OpportunityCategorySlug, "OpportunityCategoryCampaigns");
            var opportunityCategory = opportunityCategoryRepository.Get(opportunityCategorySpecification);

            if (opportunityCategory == null)
            {
                throw new OpportunityCategoryNotFoundException(ErrorMessages.OpportunityCategoryNotFound);
            }

            var result = mapper.Map<GetOpportunityCategoryBySlugResponse>(opportunityCategory);
            var response = new Response<GetOpportunityCategoryBySlugResponse>(result);

            return Task.FromResult(response);
        }
    }
}
