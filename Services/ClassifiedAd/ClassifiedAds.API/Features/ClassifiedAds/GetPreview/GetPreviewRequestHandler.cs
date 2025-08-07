using AutoMapper;
using ClassifiedAds.API.Constants;
using ClassifiedAds.Data.Relational.Interfaces;
using ClassifiedAds.Data.Relational.Enums;
using ClassifiedAds.API.Exceptions;
using ClassifiedAds.Data.Relational.Entities;
using ClassifiedAds.Data.Relational.Specifications.BrandModels;
using ClassifiedAds.Data.Relational.Specifications.BrandPools;
using ClassifiedAds.Data.Relational.Specifications.Brands;
using ClassifiedAds.Data.Relational.Specifications.Cities;
using ClassifiedAds.Data.Relational.Specifications.ClassifiedAds;
using ClassifiedAds.Data.Relational.Specifications.MetadataTypes;
using ClassifiedAds.Data.Relational.Specifications.Towns;
using ClassifiedAds.Data.Relational.ValueObjects;
using MediatR;
using SadeceMotor.Shared.Extensions;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Features.ClassifiedAds.GetPreview;

public class GetPreviewRequestHandler(
    IClassifiedAdRepository classifiedAdRepository,
    IMetadataTypeConfigRepository metadataTypeConfigRepository,
    ICityRepository cityRepository,
    ITownRepository townRepository,
    IBrandRepository brandRepository,
    IBrandModelRepository brandModelRepository,
    IMetadataTypeRepository metadataTypeRepository,
    IBrandPoolRepository brandPoolRepository,
    IMapper mapper) : IRequestHandler<GetPreviewRequest, Response<GetPreviewResponse>>
{
    public Task<Response<GetPreviewResponse>> Handle(GetPreviewRequest request, CancellationToken cancellationToken)
    {
        var classifiedAdSpecification = new GetClassifiedAdByIdSpecification(request.ClassifiedAdId, true,
            "Brand",
            "BrandModel",
            "Category",
            "City",
            "Town",
            "Metadata.Type",
            "Metadata.Value",
            "Media",
            "ClassifiedAdEdit",
            "ClassifiedAdEdit.ClassifiedAdEditMedias");
        var classifiedAd = classifiedAdRepository.Get(classifiedAdSpecification);

        if (classifiedAd == null)
        {
            throw new ClassifiedAdNotFoundException(ErrorMessages.ClassifiedAdNotFound);
        }

        var brandPollSpecification = new GetBrandPoolByClassifiedAdIdSpecification(classifiedAd.ClassifiedAdId);
        var brandPoll = brandPoolRepository.Get(brandPollSpecification);
        
        var metadataTypeConfigSpecification = new GetMetadataTypeConfigsByShowInListSpecification();
        var metadataTypeConfigs = metadataTypeConfigRepository.GetAll(metadataTypeConfigSpecification);
        var showInListMetadataTypeIds =
            metadataTypeConfigs.OrderBy(o => o.Order).Select(s => s.MetadataTypeId).ToList();

        var result = mapper.Map<GetPreviewResponse>(classifiedAd);

        result.FeaturedMetadata = result.Metadata.Where(w =>
                w.MetadataTypeId != null && showInListMetadataTypeIds.Contains(w.MetadataTypeId.Value))
            .ToList();
        result.FeaturedMetadata = showInListMetadataTypeIds
            .Join(result.FeaturedMetadata, o => o, i => i.MetadataTypeId!.Value, (o, i) => i).ToList();

        var activeEdit =
            classifiedAd.ClassifiedAdEdit.FirstOrDefault(w => w.ChangeStatusType == ClassifiedAdChangeStatusType.Draft);
        if (activeEdit != null)
        {
            result = GetEditedPreviewResponse(
                activeEdit.Data,
                activeEdit.ClassifiedAdEditMedias.ToList(),
                result,
                cityRepository,
                townRepository,
                brandRepository,
                brandModelRepository,
                metadataTypeRepository
            );
        }

        if (brandPoll != null)
        {
            result.Brand.NewBrandName = brandPoll.Name;
        }

        var response = new Response<GetPreviewResponse>(result);
        return Task.FromResult(response);
    }

    public GetPreviewResponse GetEditedPreviewResponse(
        ClassifiedAdEditData data,
        List<ClassifiedAdEditMedia>? mediaData,
        GetPreviewResponse result,
        ICityRepository cityRepository,
        ITownRepository townRepository,
        IBrandRepository brandRepository,
        IBrandModelRepository brandModelRepository,
        IMetadataTypeRepository metadataTypeRepository)
    {
        if (data is not null)
        {
            if (data.CityId != null && data.CityId != result.City.Id)
            {
                var citySpecification = new GetCityByIdSpecification(data.CityId.Value);
                var city = cityRepository.Get(citySpecification);

                if (city == null)
                {
                    throw new CityNotFoundException(ErrorMessages.CityNotFound);
                }

                result.City = new GetPreviewResponseCity
                {
                    Id = city.CityId,
                    Name = city.Name
                };
            }

            if (data.TownId != null && data.TownId != result.Town.Id)
            {
                var townSpecification = new GetTownByIdSpecification(data.TownId.Value);
                var town = townRepository.Get(townSpecification);

                if (town == null)
                {
                    throw new TownNotFoundException(ErrorMessages.TownNotFound);
                }

                result.Town = new GetPreviewResponseTown
                {
                    Id = town.TownId,
                    Name = town.Name
                };
            }

            if (data.BrandId != null && data.BrandId != result.Brand.Id)
            {
                var brandSpecification = new GetBrandByIdSpecification(data.BrandId.Value);
                var brand = brandRepository.Get(brandSpecification);

                if (brand == null)
                {
                    throw new BrandNotFoundException(ErrorMessages.BrandNotFound);
                }

                result.Brand = new GetPreviewResponseBrand()
                {
                    Id = brand.BrandId,
                    ImageUrl = brand.ImageUrl.ToAbsoluteUrl(),
                    Name = brand.Name
                };
            }

            if (data.BrandModelId != null && data.BrandModelId != result.Model.Id)
            {
                var brandModelSpecification =
                    new GetBrandModelByIdSpecification(data.BrandModelId.Value, "VehicleType");
                var brandModel = brandModelRepository.Get(brandModelSpecification);

                if (brandModel == null)
                {
                    throw new BrandModelNotFoundException(ErrorMessages.BrandModelNotFound);
                }

                result.Model = new GetPreviewResponseBrandModel
                {
                    Id = brandModel.BrandModelId,
                    ImageUrl = brandModel.ImageUrl.ToAbsoluteUrl(),
                    Name = brandModel.Name,
                    VehicleType = new GetPreviewResponseVehicleType
                    {
                        Id = brandModel.VehicleType.VehicleTypeId,
                        ImageUrl = brandModel.VehicleType.ImageUrl.ToAbsoluteUrl(),
                        Name = brandModel.VehicleType.Name
                    }
                };
            }

            result.Price = data.Price;
            result.Title = data.Title;
            result.Description = data.Description;
            result.CommunicationPreference = data.CommunicationPreference;
        

        var metadataTypeIds = data.ClassifiedAdMetadataEdits?.Select(s => s.MetadataTypeId).ToList();
        var metadataTypesSpecification = new GetMetadataTypeByIdSpecification(metadataTypeIds, "MetadataValues");
        var metadataTypes = metadataTypeRepository.GetAll(metadataTypesSpecification).ToList();
        //TODO: Refactor

        result.Metadata = data.ClassifiedAdMetadataEdits?.Where(m => m.FormType == MetadataFormType.Detail)
            .Select(m => new GetPreviewResponseMetadata
            {
                Text = m.Value,
                MetadataTypeId = m.MetadataTypeId,
                MetadataValueId = m.MetadataValueId,
                MetadataType = metadataTypes.FirstOrDefault(mt => mt.MetadataTypeId == m.MetadataTypeId)?.Name,
                MetadataValue = metadataTypes.FirstOrDefault(mt => mt.MetadataTypeId == m.MetadataTypeId)
                    ?.MetadataValues?.FirstOrDefault(mv => mv.MetadataValueId == m.MetadataValueId)?.Value
            }).ToList() ?? new List<GetPreviewResponseMetadata>();

        result.AdditionalMetadata = data.ClassifiedAdMetadataEdits
            ?.Where(m => m.FormType == MetadataFormType.AdditionalDetail)?
            .Select(m => new GetPreviewResponseMetadata
            {
                Text = m.Value,
                MetadataTypeId = m.MetadataTypeId,
                MetadataValueId = m.MetadataValueId,
                MetadataType = metadataTypes.FirstOrDefault(mt => mt.MetadataTypeId == m.MetadataTypeId)?.Name,
                MetadataValue = metadataTypes.FirstOrDefault(mt => mt.MetadataTypeId == m.MetadataTypeId)
                    ?.MetadataValues?.FirstOrDefault(mv => mv.MetadataValueId == m.MetadataValueId)?.Value
            }).ToList() ?? new List<GetPreviewResponseMetadata>();
        }

        if (mediaData != null)
        {
            result.Media ??= [];
            foreach (var mediaRecord in mediaData)
            {
                if (result.Media.Any(x => x.Id == mediaRecord.ClassifiedAdMediaId))
                {
                    result.Media.Remove(result.Media.First(x => x.Id == mediaRecord.ClassifiedAdMediaId));
                }
                if (mediaRecord.DeletedBy != null)
                { 
                    continue;
                }
                result.Media.Add(new GetPreviewResponseMedia
                {
                    Id = mediaRecord.ClassifiedAdMediaId,
                    Url = mediaRecord.Url.ToAbsoluteUrl(),
                    IsCover = mediaRecord.IsCover,
                    Order = mediaRecord.Order,
                    Type = mediaRecord.MediaType
                });
            }
        }

        result.HasEdit = true;

        return result;
    }
}