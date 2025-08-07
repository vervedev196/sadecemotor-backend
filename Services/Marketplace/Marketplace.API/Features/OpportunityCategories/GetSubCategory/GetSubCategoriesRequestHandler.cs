using AutoMapper;
using Marketplace.API.Constants;
using Marketplace.API.Exceptions;
using Marketplace.API.Features.OpportunityCategories.GetBySlug;
using Marketplace.Data.Relational.Interfaces;
using Marketplace.Data.Relational.Specifications.OpportunityCategories;
using MediatR;
using SadeceMotor.Shared.Models;

namespace Marketplace.API.Features.OpportunityCategories.GetSubCategory;

public class GetSubCategoriesRequestHandler(
    IOpportunityCategoryRepository opportunityCategoryRepository,
    IMapper mapper) : IRequestHandler<GetSubCategoriesRequest, Response<List<GetSubCategoriesResponse>>>
{
    public Task<Response<List<GetSubCategoriesResponse>>> Handle(GetSubCategoriesRequest request, CancellationToken cancellationToken)
    {
        var opportunityCategorySpecification =
            new GetSubOpportunityCategorySpecification(request.OpportunityCategoryId);
        var opportunityCategory = opportunityCategoryRepository.GetAll(opportunityCategorySpecification);

        if (opportunityCategory == null)
        {
            throw new OpportunityCategoryNotFoundException(ErrorMessages.OpportunityCategoryNotFound);
        }

        var result = mapper.Map<List<GetSubCategoriesResponse>>(opportunityCategory);
        var response = new Response<List<GetSubCategoriesResponse>>(result);

        return Task.FromResult(response);
    }
}