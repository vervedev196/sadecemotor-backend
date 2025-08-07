using AutoMapper;
using ClassifiedAds.Data.Relational.Interfaces;
using ClassifiedAds.Data.Relational.Specifications.Categories;
using MediatR;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Features.Categories.Search;

public class SearchCategoriesRequestHandler(ICategoryRepository categoryRepository, IMapper mapper) : IRequestHandler<SearchCategoriesRequest, PagedResponse<SearchCategoriesResponse>>
{
    public Task<PagedResponse<SearchCategoriesResponse>> Handle(SearchCategoriesRequest request, CancellationToken cancellationToken)
    {
        var categoriesSpecification = new SearchCategoriesSpecification(request.GetMainCategories, request.SearchTerm, request.CategoryType, request.PageIndex - 1, request.PageSize);
        var categories = categoryRepository.GetAll(categoriesSpecification);
        var categoriesCount = categoryRepository.Count(categoriesSpecification);

        var result = mapper.Map<List<SearchCategoriesResponse>>(categories);
        var response = new PagedResponse<SearchCategoriesResponse>(result, categoriesCount, request.PageIndex, request.PageSize);

        return Task.FromResult(response);
    }
}