using AutoMapper;
using MediatR;
using Marketplace.Data.Relational.Interfaces;
using Marketplace.Data.Relational.Specifications.OpportunityCategories;
using SadeceMotor.Shared.Models;

namespace Marketplace.API.Features.OpportunityCategories.GetAll
{
    public class GetAllOpportunityCategoriesRequestHandler(
    IOpportunityCategoryRepository opportunityCategoryRepository,
    IMapper mapper) : IRequestHandler<GetAllOpportunityCategoriesRequest, PagedResponse<GetAllOpportunityCategoriesResponse>>
    {
        public Task<PagedResponse<GetAllOpportunityCategoriesResponse>> Handle(GetAllOpportunityCategoriesRequest request, CancellationToken cancellationToken)
        {
            var pageIndex = request.PageIndex - 1;

            var opportunityCategoriesSpecification = new GetAllOpportunityCategorySpecification(pageIndex, request.PageSize);
            var opportunityCategories = opportunityCategoryRepository.GetAll(opportunityCategoriesSpecification);
            var count = opportunityCategoryRepository.Count(opportunityCategoriesSpecification);

            var result = mapper.Map<List<GetAllOpportunityCategoriesResponse>>(opportunityCategories);
            var response = new PagedResponse<GetAllOpportunityCategoriesResponse>(result, count, request.PageIndex, request.PageSize);

            return Task.FromResult(response);
        }
    }
}
