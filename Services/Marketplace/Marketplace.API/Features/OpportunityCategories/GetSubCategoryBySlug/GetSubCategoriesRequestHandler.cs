using AutoMapper;
using Marketplace.API.Constants;
using Marketplace.API.Exceptions;
using Marketplace.Data.Relational.Interfaces;
using Marketplace.Data.Relational.Specifications.OpportunityCategories;
using MediatR;
using SadeceMotor.Shared.Models;

namespace Marketplace.API.Features.OpportunityCategories.GetSubCategoryBySlug;

public class GetSubCategoriesBySlugRequestHandler(
    IOpportunityCategoryRepository opportunityCategoryRepository,
    IMapper mapper) : IRequestHandler<GetSubCategoriesBySlugRequest, Response<List<GetSubCategoriesBySlugResponse>>>
{
    public Task<Response<List<GetSubCategoriesBySlugResponse>>> Handle(GetSubCategoriesBySlugRequest request, CancellationToken cancellationToken)
    {
        var opportunityCategorySpecification =
            new GetOpportunityCategoryBySlugSpecification(request.Slug);
        var opportunityCategory = opportunityCategoryRepository.Get(opportunityCategorySpecification);

        if (opportunityCategory == null)
        {
            throw new OpportunityCategoryNotFoundException(ErrorMessages.OpportunityCategoryNotFound);
        }
        
        var subCategories  = opportunityCategoryRepository
            .GetAll(new GetSubOpportunityCategorySpecification(opportunityCategory.OpportunityCategoryId));
        
        var result = mapper.Map<List<GetSubCategoriesBySlugResponse>>(subCategories);
        var response = new Response<List<GetSubCategoriesBySlugResponse>>(result);

        return Task.FromResult(response);
    }
}