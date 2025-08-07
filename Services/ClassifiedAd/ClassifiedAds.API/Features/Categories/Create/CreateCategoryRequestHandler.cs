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

namespace ClassifiedAds.API.Features.Categories.Create;

public class CreateCategoryRequestHandler(ICategoryRepository categoryRepository, IStorage storage, IMapper mapper) : IRequestHandler<CreateCategoryRequest, Response<CreateCategoryResponse>>
{
    public async Task<Response<CreateCategoryResponse>> Handle(CreateCategoryRequest request, CancellationToken cancellationToken)
    {
        var mainCategorySpecification = new GetMainCategoryByTypeSpecification(request.CategoryType);
        var mainCategory = categoryRepository.Get(mainCategorySpecification);
        
        if (mainCategory == null)
        {
            throw new CategoryNotFoundException(ErrorMessages.CategoryNotFound);
        }
        
        var categorySpecification = new GetCategoryByNameSpecification(request.Name, mainCategory.CategoryId);
        var category = categoryRepository.Get(categorySpecification);
        if (category != null)
        {
            throw new CategoryAlreadyExistException(ErrorMessages.CategoryAlreadyExist);
        }

        var imageUrl = request.Image != null
            ? await storage.UploadFileAsync("classifieds-service/category", request.Name.GenerateSlug(), request.Image)
            : "";
        
        category = new Category(request.Name, mainCategory.CategoryId, imageUrl, request.BigCoverPhoto, request.CategoryType, request.Order, request.Slug);
        categoryRepository.Add(category);
        await categoryRepository.SaveAsync(cancellationToken);

        var result = mapper.Map<CreateCategoryResponse>(category);
        var response = new Response<CreateCategoryResponse>(result);
        return response;
    }
}