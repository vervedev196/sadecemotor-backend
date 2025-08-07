using AutoMapper;
using ClassifiedAds.API.Constants;
using ClassifiedAds.Data.Relational.Interfaces;
using ClassifiedAds.API.Exceptions;
using ClassifiedAds.Data.Relational.Specifications.Categories;
using MediatR;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Features.Categories.GetById;

public class GetCategoriesByParentIdRequestHandler(ICategoryRepository categoryRepository, IMapper mapper) : IRequestHandler<GetCategoriesByParentIdRequest, Response<List<GetCategoriesByParentIdResponse>>>
{
    public Task<Response<List<GetCategoriesByParentIdResponse>>> Handle(GetCategoriesByParentIdRequest request, CancellationToken cancellationToken)
    {
        var categoriesSpecification = new GetCategoriesByParentIdSpecification(request.Id, "ChildCategories");
        var categories = categoryRepository.GetAll(categoriesSpecification);

        if (!categories.Any())
        {
            throw new ChildCategoriesNotFoundException(ErrorMessages.ChildCategoriesNotFound);
        }

        var result = mapper.Map<List<GetCategoriesByParentIdResponse>>(categories);
        var response = new Response<List<GetCategoriesByParentIdResponse>>(result);

        return Task.FromResult(response);
    }
}