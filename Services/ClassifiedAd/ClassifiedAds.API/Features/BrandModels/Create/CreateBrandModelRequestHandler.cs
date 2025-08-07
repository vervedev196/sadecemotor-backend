using AutoMapper;
using ClassifiedAds.API.Constants;
using ClassifiedAds.Data.Relational.Interfaces;
using ClassifiedAds.API.Exceptions;
using ClassifiedAds.Data.ElasticSearch.Entities;
using ClassifiedAds.Data.ElasticSearch.Interfaces;
using ClassifiedAds.Data.Relational.Specifications.Brands;
using ClassifiedAds.Data.Relational.Specifications.VehicleTypes;
using MediatR;
using SadeceMotor.Shared.Extensions;
using SadeceMotor.Shared.Interfaces;
using SadeceMotor.Shared.Models;
using BrandModel = ClassifiedAds.Data.Relational.Entities.BrandModel;

namespace ClassifiedAds.API.Features.BrandModels.Create;

public class CreateBrandModelRequestHandler(
    IBrandRepository brandRepository,
    IBrandModelRepository brandModelRepository,
    IVehicleTypeRepository vehicleTypeRepository,
    IStorage storage,
    IElasticFilterSlugRepository elasticFilterSlugRepository,
    IMapper mapper) : IRequestHandler<CreateBrandModelRequest, Response<CreateBrandModelResponse>>
{
    public async Task<Response<CreateBrandModelResponse>> Handle(CreateBrandModelRequest request, CancellationToken cancellationToken)
    {
        var brandSpecification = new GetBrandByIdSpecification(request.BrandId, "Models", "Category");
        var brand = brandRepository.Get(brandSpecification);

        if (brand == null)
        {
            throw new BrandNotFoundException(ErrorMessages.BrandNotFound);
        }

        var hasBrandModel = brand.Models.Any(model => model.Name == request.Name);
        if (hasBrandModel)
        {
            throw new BrandModelAlreadyExistException(ErrorMessages.BrandModelAlreadyExist);
        }

        var vehicleTypeByIdSpecification = new GetVehicleTypeByIdSpecification(request.VehicleTypeId);
        var hasVehicleType = vehicleTypeRepository.Any(vehicleTypeByIdSpecification);
        if (!hasVehicleType)
        {
            throw new VehicleTypeNotFoundException(ErrorMessages.VehicleTypeNotFound);
        }

        var imageUrl = request.Image != null
            ? await storage.UploadFileAsync("classifieds-service/brand", request.Name.GenerateSlug(), request.Image)
            : "";


        var brandModel = new BrandModel(request.BrandId, request.VehicleTypeId, request.Name, imageUrl, request.Slug, request.CreatedBy);

        brandModelRepository.Add(brandModel);
        await brandModelRepository.SaveAsync(cancellationToken);

        var brandSlug = new FilterSlug
        {
            CategoryId = brandModel.Brand.CategoryId,
            Slug = $"{brandModel.Brand.Slug}-{brandModel.Brand.Category.Slug}",
            Id = $"{brandModel.Brand.Slug}-{brandModel.Brand.Category.Slug}",
            BrandId = brandModel.Brand.BrandId
        };
        elasticFilterSlugRepository.Update(brandSlug);

        var result = mapper.Map<CreateBrandModelResponse>(brandModel);
        var response = new Response<CreateBrandModelResponse>(result);

        return response;
    }
}