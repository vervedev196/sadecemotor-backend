using AutoMapper;
using Content.API.Data.Interfaces;
using Content.API.Specifications.BlogCategories;
using MediatR;
using SadeceMotor.Shared.Models;

namespace Content.API.Features.BlogCategories.GetAll;

public class GetAllBlogCategoriesRequestHandler(IBlogCategoryRepository blogCategoryRepository, IMapper mapper) : IRequestHandler<GetAllBlogCategoriesRequest, Response<List<GetAllBlogCategoriesResponse>>>
{
    public Task<Response<List<GetAllBlogCategoriesResponse>>> Handle(GetAllBlogCategoriesRequest request, CancellationToken cancellationToken)
    {
        var brandModelsSpecification = new GetAllBlogCategoriesSpecification();
        var brandModels = blogCategoryRepository.GetAll(brandModelsSpecification);

        var result = mapper.Map<List<GetAllBlogCategoriesResponse>>(brandModels);
        var response = new Response<List<GetAllBlogCategoriesResponse>>(result);

        return Task.FromResult(response);
    }
}