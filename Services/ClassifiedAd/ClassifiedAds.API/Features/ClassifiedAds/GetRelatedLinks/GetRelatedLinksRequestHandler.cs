using ClassifiedAds.API.Constants;
using ClassifiedAds.Data.Relational.Interfaces;
using ClassifiedAds.Data.Relational.Enums;
using ClassifiedAds.API.Exceptions;
using ClassifiedAds.Data.Relational.Specifications.BrandModels;
using ClassifiedAds.Data.Relational.Specifications.Brands;
using ClassifiedAds.Data.Relational.Specifications.Categories;
using ClassifiedAds.Data.Relational.Specifications.Cities;
using ClassifiedAds.Data.Relational.Specifications.MetadataValues;
using ClassifiedAds.Data.Relational.Specifications.VehicleTypes;
using MediatR;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Features.ClassifiedAds.GetRelatedLinks;

public class GetRelatedLinksRequestHandler(
    ICategoryRepository categoryRepository,
    IBrandModelRepository brandModelRepository,
    ICityRepository cityRepository,
    IBrandRepository brandRepository,
    IMetadataValueRepository metadataValueRepository,
    IVehicleTypeRepository vehicleTypeRepository)
    : IRequestHandler<GetRelatedLinksRequest, Response<GetRelatedLinksResponse>>
{
    public Task<Response<GetRelatedLinksResponse>> Handle(GetRelatedLinksRequest request,
        CancellationToken cancellationToken)
    {
        var result = new GetRelatedLinksResponse();

        var categorySpecification = new GetCategoryByIdSpecification(request.CategoryId, "ParentCategory");
        var category = categoryRepository.Get(categorySpecification);

        var brandModelsSpecification = new GetBrandModelsByBrandIdSpecification(request.BrandId, "Brand", "Brand.Category");
        var brandModels = brandModelRepository.GetAll(brandModelsSpecification).Where(w=> w.LastClassifiedAdDate == null);

        result.Models = brandModels.Select(
            s => new RelatedLinkItemResponse(
                s.Name, 
                string.Empty, 
                new GetClassifiedAdRelatedQuery()
                {
                    BrandIds = [s.BrandId],
                    BrandModelIds = [s.BrandModelId], 
                    FilterSlug = $"{s.Brand.Slug}-{s.Slug}-{s.Brand.Category.Slug}"
                })
            ).ToList();
        
        if (request.BrandModelId != null)
        {
            var citiesSpecification = new GetCitiesByRelatedClassifiedAdBrandModelIdSpecification(request.BrandModelId.Value);
            var cities = cityRepository.GetAll(citiesSpecification).Where(w => w.LastClassifiedAdDate == null);

            result.Cities = cities.Select(s =>
                new RelatedLinkItemResponse(s.Name, string.Empty,
                    new GetClassifiedAdRelatedQuery() { CityIds = [s.CityId] })).ToList();
        }

        var brandsSpecification = new GetBrandsByCategoryIdSpecification(request.CategoryId);
        var brands = brandRepository.GetAll(brandsSpecification).Where(w => w.LastClassifiedAdDate == null);
        var categorySlug = category.ParentCategoryId != null ? category.ParentCategory.Slug : category.Slug;
        result.Brands = brands.Select(s => new RelatedLinkItemResponse(s.Name, string.Empty,
            new GetClassifiedAdRelatedQuery() { CategoryType = category.CategoryType, BrandIds = [s.BrandId], FilterSlug = $"{s.Slug}-{category.Slug}"})).ToList();
        
        if (category != null && category.CategoryType == CategoryType.Motorcycle)
        {
            var metadataValuesSpecification =
                new GetMetadataValuesByMetadataConstantTypeSpecification(MetadataConstantType.EngineDisplacement);
            var metadataValues = metadataValueRepository.GetAll(metadataValuesSpecification);

            result.EngineTypes = metadataValues.Select(s => new RelatedLinkItemResponse(s.Value, string.Empty,
                new GetClassifiedAdRelatedQuery()
                {
                    MetadataFilters = new List<MetadataFilterQuery>()
                    {
                        new MetadataFilterQuery()
                        {
                            Id = s.MetadataTypeId,
                            Values = [s.MetadataValueId]
                        }
                    }
                })).ToList();
            
            var vehicleTypeSpecification = new GetAllVehicleSpecification();
            var vehicleTypes = vehicleTypeRepository.GetAll(vehicleTypeSpecification).Where(w => w.LastClassifiedAdDate == null);

            result.MotorcycleTypes = vehicleTypes.Select(s => new RelatedLinkItemResponse(s.Name, string.Empty,
                new GetClassifiedAdRelatedQuery() { VehicleTypeIds = [s.VehicleTypeId] })).ToList();
        }
        
        var response = new Response<GetRelatedLinksResponse>(result);
        return Task.FromResult(response);
    }
}