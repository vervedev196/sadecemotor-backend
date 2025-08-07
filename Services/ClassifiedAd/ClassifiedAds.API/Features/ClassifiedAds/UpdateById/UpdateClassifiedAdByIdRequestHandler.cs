using ClassifiedAds.API.Constants;
using ClassifiedAds.API.Exceptions;
using ClassifiedAds.Data.Relational.Entities;
using ClassifiedAds.Data.Relational.Enums;
using ClassifiedAds.Data.Relational.Interfaces;
using ClassifiedAds.Data.Relational.Specifications.BrandModels;
using ClassifiedAds.Data.Relational.Specifications.Brands;
using ClassifiedAds.Data.Relational.Specifications.Categories;
using ClassifiedAds.Data.Relational.Specifications.Cities;
using ClassifiedAds.Data.Relational.Specifications.ClassifiedAds;
using ClassifiedAds.Data.Relational.Specifications.MetadataForms;
using ClassifiedAds.Data.Relational.Specifications.Towns;
using MassTransit;
using MediatR;
using Microsoft.Extensions.Caching.Distributed;
using SadeceMotor.Shared.Constants;
using SadeceMotor.Shared.Contracts.ClassifiedAd.ClassifiedAds;
using SadeceMotor.Shared.Enums;

namespace ClassifiedAds.API.Features.ClassifiedAds.UpdateById;

public class UpdateClassifiedAdByIdRequestHandler(
    IBrandRepository brandRepository,
    IBrandModelRepository brandModelRepository,
    ICategoryRepository categoryRepository,
    IClassifiedAdRepository classifiedAdRepository,
    ICityRepository cityRepository,
    ITownRepository townRepository,
    IMetadataRepository metadataRepository,
    IMetadataFormRepository metadataFormRepository,
    IDistributedCache distributedCache,
    IBus bus) : IRequestHandler<UpdateClassifiedAdByIdRequest>
{
    public async Task Handle(UpdateClassifiedAdByIdRequest request, CancellationToken cancellationToken)
    {
        var classifiedAdSpecification = new GetClassifiedAdByIdSpecification(request.Id, "Metadata");
        var classifiedAd = classifiedAdRepository.Get(classifiedAdSpecification);

        if (classifiedAd == null)
        {
            throw new ClassifiedAdNotFoundException(ErrorMessages.ClassifiedAdNotFound);
        }

        var hasCategorySpecification = new GetCategoryByIdSpecification(request.CategoryId);
        var hasCategory = categoryRepository.Any(hasCategorySpecification);

        if (!hasCategory)
        {
            throw new CategoryNotFoundException(ErrorMessages.CategoryNotFound);
        }

        var hasCitySpecification = new GetCityByIdSpecification(request.CityId);
        var hasCity = cityRepository.Any(hasCitySpecification);

        if (!hasCity)
        {
            throw new CityNotFoundException(ErrorMessages.CityNotFound);
        }

        var hasTownSpecification = new GetTownByIdSpecification(request.TownId);
        var hasTown = townRepository.Any(hasTownSpecification);

        if (!hasTown)
        {
            throw new TownNotFoundException(ErrorMessages.TownNotFound);
        }

        if (request.BrandId.HasValue)
        {
            var getBrandByIdSpecification = new GetBrandByIdSpecification(request.BrandId.Value);
            var brand = brandRepository.Get(getBrandByIdSpecification);

            if (brand == null)
            {
                throw new BrandNotFoundException(ErrorMessages.BrandNotFound);
            }
            else if (brand.CategoryId != request.CategoryId)
            {
                throw new CategoryBrandCategoryException(ErrorMessages.CategoryBrandCategoryMismatch);
            }

            classifiedAd.ChangeBrand(request.BrandId.Value, request.ModifiedBy);
        }

        if (request.ModelId.HasValue)
        {
            var hasBrandModelSpecification = new GetBrandModelByIdSpecification(request.ModelId.Value);
            var hasBrandModel = brandModelRepository.Any(hasBrandModelSpecification);

            if (!hasBrandModel)
            {
                throw new BrandModelNotFoundException(ErrorMessages.BrandModelNotFound);
            }

            classifiedAd.ChangeBrandModel(request.ModelId.Value, request.ModifiedBy);
        }

        var metadataFormsSpecification = new GetMetadataFormsByCategoryIdSpecification(request.CategoryId, [MetadataFormType.Detail, MetadataFormType.AdditionalDetail], "MetadataType", "MetadataType.MetadataValues");
        var metadataForms = metadataFormRepository.GetAll(metadataFormsSpecification).ToList();

        if (metadataForms.Count != 0)
        {
            var requiredForms = metadataForms.Where(form => form.Required).ToList();
            if (requiredForms.Count != 0)
            {
                var selectedForms = request.Details.Select(form => form.TypeId).ToList();
                var exceptedForms = requiredForms.ExceptBy(selectedForms, form => form.MetadataTypeId).ToList();
                if (exceptedForms.Count != 0)
                {
                    var labels = string.Join(",", exceptedForms.Select(form => form.Label).ToList());
                    throw new DynamicFormValueMissingException(ErrorMessages.DynamicFormValuesAreRequired(labels));
                }
            }
        }

        classifiedAd.Update(request.Title, request.Description, request.CommunicationPreference, request.CityId, request.TownId, request.CategoryId, request.ModifiedBy);
        classifiedAd.UpdatePrice(request.Price, request.ModifiedBy);
        classifiedAd.Metadata.Clear();
        classifiedAdRepository.Update(classifiedAd);

        foreach (var formDetail in request.Details)
        {
            var metadataForm = metadataForms.FirstOrDefault(form => form.MetadataTypeId == formDetail.TypeId);
            if(metadataForm == null) continue; //WARNING: Bu kısım ileride düzenlenebilir.- Muayene Geçerlilik tarihi için fixlendi. 
            
            MetadataValue? metadataValue = null;
            if (metadataForm.ControlType == ControlType.Dropdown || metadataForm.ControlType == ControlType.CheckboxGroup)
            {
                if(formDetail.Value == null) continue;
                
                metadataValue = metadataForm.MetadataType.MetadataValues.FirstOrDefault(value => value.MetadataValueId == Guid.Parse(formDetail.Value));
                if (metadataValue == null)
                {
                    throw new DynamicFormValueMissingException(ErrorMessages.DynamicFormValuesAreWrong(metadataForm.Label));
                }
            }

            var metadata = new Metadata(classifiedAd.ClassifiedAdId, metadataForm.MetadataTypeId,
                metadataValue?.MetadataValueId, metadataValue == null ? formDetail.Value : null, metadataForm.FormType, request.ModifiedBy);
            metadataRepository.Add(metadata);
        }

        await classifiedAdRepository.SaveAsync(cancellationToken);

        await distributedCache.RemoveAsync(CacheKeys.ClassifiedAdDetail(classifiedAd.ClassifiedAdNumber), cancellationToken);
        
        await bus.Publish(new ClassifiedAdUpdatedEvent(NotificationType.ClassifiedAdUpdated, classifiedAd.ClassifiedAdId, classifiedAd.CustomerId), cancellationToken);
    }
}