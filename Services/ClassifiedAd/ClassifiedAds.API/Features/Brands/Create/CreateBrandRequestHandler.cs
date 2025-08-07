using AutoMapper;
using ClassifiedAds.API.Constants;
using ClassifiedAds.Data.Relational.Interfaces;
using ClassifiedAds.API.Exceptions;
using ClassifiedAds.Data.ElasticSearch.Entities;
using ClassifiedAds.Data.ElasticSearch.Interfaces;
using ClassifiedAds.Data.Relational.Specifications.Brands;
using ClassifiedAds.Data.Relational.Specifications.Categories;
using MediatR;
using SadeceMotor.Shared.Extensions;
using SadeceMotor.Shared.Interfaces;
using SadeceMotor.Shared.Models;
using Brand = ClassifiedAds.Data.Relational.Entities.Brand;

namespace ClassifiedAds.API.Features.Brands.Create;

public class CreateBrandRequestHandler(IBrandRepository brandRepository, ICategoryRepository categoryRepository, IStorage storage, IElasticFilterSlugRepository elasticFilterSlugRepository, IMapper mapper) : IRequestHandler<CreateBrandRequest, Response<CreateBrandResponse>>
{
    public async Task<Response<CreateBrandResponse>> Handle(CreateBrandRequest request, CancellationToken cancellationToken)
    {
        var brandSpecification = new GetBrandByNameSpecification(request.Name);
        var brand = brandRepository.Get(brandSpecification);
        if (brand != null)
        {
            throw new BrandAlreadyExistException(ErrorMessages.BrandAlreadyExist);
        }
        
        var hasCategorySpecification = new GetCategoryByIdSpecification(request.CategoryId);
        var hasCategory = categoryRepository.Get(hasCategorySpecification);

        if (hasCategory == null)
        {
            throw new CategoryNotFoundException(ErrorMessages.CategoryNotFound);
        }

        var imageUrl = request.Image != null
            ? await storage.UploadFileAsync("classifieds-service/brand", request.Name.GenerateSlug(), request.Image)
            : "";
        
        brand = new Brand(request.CategoryId, request.Name, imageUrl, request.FeaturedOrder, request.CreatedBy, request.Slug);
        brandRepository.Add(brand);
        await brandRepository.SaveAsync(cancellationToken);

        var brandSlug = new FilterSlug
        {
            CategoryId = brand.CategoryId,
            Slug = $"{brand.Slug}-{hasCategory.Slug}",
            Id = $"{brand.Slug}-{hasCategory.Slug}",
            BrandId = brand.BrandId
        };
        elasticFilterSlugRepository.Update(brandSlug);
        
        var result = mapper.Map<CreateBrandResponse>(brand);
        var response = new Response<CreateBrandResponse>(result);
        return response;
    }
}