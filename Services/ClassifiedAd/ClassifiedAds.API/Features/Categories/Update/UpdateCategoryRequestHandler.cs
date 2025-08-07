using AutoMapper;
using ClassifiedAds.API.Constants;
using ClassifiedAds.Data.Relational.Entities;
using ClassifiedAds.Data.Relational.Interfaces;
using ClassifiedAds.API.Exceptions;
using ClassifiedAds.Data.Relational.Specifications.Brands;
using ClassifiedAds.Data.Relational.Specifications.Categories;
using MediatR;
using SadeceMotor.Shared.Extensions;
using SadeceMotor.Shared.Interfaces;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Features.Categories.Update;

public class UpdateCategoryRequestHandler(ICategoryRepository categoryRepository, IStorage storage, IMapper mapper) : IRequestHandler<UpdateCategoryRequest, Response<UpdateCategoryResponse>>
{
    public async Task<Response<UpdateCategoryResponse>> Handle(UpdateCategoryRequest request, CancellationToken cancellationToken)
    {
        var categorySpecification = new GetCategoryByIdSpecification(request.CategoryId);
        var category = categoryRepository.Get(categorySpecification);
        if (category == null)
        {
            throw new CategoryNotFoundException(ErrorMessages.CategoryNotFound);
        }

        var imageUrl = request.Image != null
            ? await storage.UploadFileAsync("classifieds-service/category", request.Name.GenerateSlug(), request.Image)
            : category.ImageUrl;
        
        category.Update(request.Name, imageUrl, request.BigCoverPhoto,  request.Slug, request.Order);
        categoryRepository.Update(category);
        await categoryRepository.SaveAsync(cancellationToken);

        var result = mapper.Map<UpdateCategoryResponse>(category);
        var response = new Response<UpdateCategoryResponse>(result);
        return response;
    }
}