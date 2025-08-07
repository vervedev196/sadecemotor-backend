using AutoMapper;
using ClassifiedAds.Data.Relational.Interfaces;
using ClassifiedAds.Data.Relational.Specifications.Categories;
using MediatR;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Features.Categories.GetAll;

public class GetAllCategoriesRequestHandler(ICategoryRepository categoryRepository, IMapper mapper) : IRequestHandler<GetAllCategoriesRequest, Response<List<GetAllCategoriesResponse>>>
{
    public Task<Response<List<GetAllCategoriesResponse>>> Handle(GetAllCategoriesRequest request, CancellationToken cancellationToken)
    {
        var categoriesSpecification = new GetAllParentCategoriesSpecification("ChildCategories");
        var categories = categoryRepository.GetAll(categoriesSpecification);

        var result = mapper.Map<List<GetAllCategoriesResponse>>(categories);
        var response = new Response<List<GetAllCategoriesResponse>>(result);

        return Task.FromResult(response);
    }
}