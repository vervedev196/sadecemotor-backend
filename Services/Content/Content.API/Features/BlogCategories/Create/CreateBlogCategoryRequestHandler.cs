using AutoMapper;
using Content.API.Constants;
using Content.API.Data.Entities;
using Content.API.Data.Interfaces;
using Content.API.Exceptions;
using Content.API.Specifications.BlogCategories;
using MediatR;
using SadeceMotor.Shared.Models;

namespace Content.API.Features.BlogCategories.Create;

public class CreateBlogCategoryRequestHandler(IBlogCategoryRepository blogCategoryRepository, IMapper mapper)
    : IRequestHandler<CreateBlogCategoryRequest, Response<CreateBlogCategoryResponse>>
{
    public async Task<Response<CreateBlogCategoryResponse>> Handle(CreateBlogCategoryRequest request,
        CancellationToken cancellationToken)
    {
        if (request.ParentBlogCategoryId != null)
        {
            var brandSpecification =
                new GetBlogCategoryByIdSpecification(request.ParentBlogCategoryId.Value);
            var brand = blogCategoryRepository.Get(brandSpecification);

            if (brand == null)
            {
                throw new BlogCategoryNotFoundException(ErrorMessages.BlogCategoryNotFound);
            }
        }

        var brandModel = new BlogCategory(request.Name, request.ParentBlogCategoryId, request.CreatedBy);
        blogCategoryRepository.Add(brandModel);
        await blogCategoryRepository.SaveAsync(cancellationToken);

        var result = mapper.Map<CreateBlogCategoryResponse>(brandModel);
        var response = new Response<CreateBlogCategoryResponse>(result);

        return response;
    }
}