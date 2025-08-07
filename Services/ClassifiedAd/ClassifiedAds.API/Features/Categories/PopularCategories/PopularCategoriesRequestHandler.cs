using AutoMapper;
using ClassifiedAds.Data.Relational.Entities;
using ClassifiedAds.Data.Relational.Interfaces;
using ClassifiedAds.Data.Relational.Specifications.Categories;
using MediatR;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Features.Categories.PopularCategories;

public class PopularCategoriesRequestHandler(ICategoryRepository categoryRepository, IMapper mapper)
    : IRequestHandler<PopularCategoriesRequest, Response<List<PopularCategoriesResponse>>>
{
    public Task<Response<List<PopularCategoriesResponse>>> Handle(PopularCategoriesRequest request,
        CancellationToken cancellationToken)
    {
        var categorySpecification = new GetAllCategoriesByTypeSpecification(request.CategoryType);
        var categories = categoryRepository.GetAll(categorySpecification).ToList();

        var result = mapper.Map<List<PopularCategoriesResponse>>(categories);
        return Task.FromResult(new Response<List<PopularCategoriesResponse>>(result));
    }
}