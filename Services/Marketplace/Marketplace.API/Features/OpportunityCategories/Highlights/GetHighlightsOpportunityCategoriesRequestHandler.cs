using AutoMapper;
using MediatR;
using Marketplace.Data.Relational.Interfaces;
using Marketplace.Data.Relational.Specifications.OpportunityCategories;
using SadeceMotor.Shared.Models;

namespace Marketplace.API.Features.OpportunityCategories.Highlights;

public class GetHighlightsOpportunityCategoriesRequestHandler(
    IOpportunityCategoryRepository opportunityCategoryRepository,
    IMapper mapper) : IRequestHandler<GetHighlightsOpportunityCategoriesRequest, PagedResponse<GetHighlightsOpportunityCategoriesResponse>>
{
    public Task<PagedResponse<GetHighlightsOpportunityCategoriesResponse>> Handle(GetHighlightsOpportunityCategoriesRequest request, CancellationToken cancellationToken)
    {
        var pageIndex = request.PageIndex.HasValue ? request.PageIndex - 1 : request.PageIndex;

        var opportunityCategoriesSpecification = new GetAllOpportunityCategorySpecification(request.ShowOnHomepage, pageIndex, request.PageSize, "OpportunityCategoryCampaigns");
        var opportunityCategories = opportunityCategoryRepository.GetAll(opportunityCategoriesSpecification);
        var count = opportunityCategoryRepository.Count(opportunityCategoriesSpecification);

        var result = mapper.Map<List<GetHighlightsOpportunityCategoriesResponse>>(opportunityCategories);
        var response = new PagedResponse<GetHighlightsOpportunityCategoriesResponse>(
            result, count, request.PageIndex.HasValue ? request.PageIndex.Value : 1, request.PageSize.HasValue ? request.PageSize.Value : count);

        return Task.FromResult(response);
    }
}