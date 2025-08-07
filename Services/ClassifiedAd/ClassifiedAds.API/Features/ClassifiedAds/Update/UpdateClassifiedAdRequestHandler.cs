using ClassifiedAds.API.Constants;
using ClassifiedAds.Data.Relational.Entities;
using ClassifiedAds.Data.Relational.Interfaces;
using ClassifiedAds.Data.Relational.Enums;
using ClassifiedAds.API.Exceptions;
using ClassifiedAds.Data.Relational.Specifications.BrandModels;
using ClassifiedAds.Data.Relational.Specifications.Brands;
using ClassifiedAds.Data.Relational.Specifications.Categories;
using ClassifiedAds.Data.Relational.Specifications.Cities;
using ClassifiedAds.Data.Relational.Specifications.ClassifiedAdEdits;
using ClassifiedAds.Data.Relational.Specifications.ClassifiedAds;
using ClassifiedAds.Data.Relational.Specifications.MetadataForms;
using ClassifiedAds.Data.Relational.Specifications.Towns;
using ClassifiedAds.Data.Relational.ValueObjects;
using MassTransit;
using MediatR;
using Microsoft.Extensions.Caching.Distributed;
using SadeceMotor.Shared.Constants;
using SadeceMotor.Shared.Contracts.ClassifiedAd.ClassifiedAds;
using SadeceMotor.Shared.Enums;

namespace ClassifiedAds.API.Features.ClassifiedAds.Update;

public class UpdateClassifiedAdRequestHandler(
    IBrandRepository brandRepository,
    IBrandModelRepository brandModelRepository,
    ICategoryRepository categoryRepository,
    IClassifiedAdRepository classifiedAdRepository,
    ICityRepository cityRepository,
    ITownRepository townRepository,
    IClassifiedAdEditRepository classifiedAdEditRepository,
    IMetadataFormRepository metadataFormRepository,
    IMetadataRepository metadataRepository,
    IBus bus,
    IDistributedCache distributedCache
) : IRequestHandler<UpdateClassifiedAdRequest>
{
    public async Task Handle(UpdateClassifiedAdRequest request, CancellationToken cancellationToken)
    {
        var classifiedAdSpecification = new GetClassifiedAdByIdSpecification(request.Id, "Metadata");
        var classifiedAd = classifiedAdRepository.Get(classifiedAdSpecification);

        if (classifiedAd == null)
        {
            throw new ClassifiedAdNotFoundException(ErrorMessages.ClassifiedAdNotFound);
        }

        var isActiveEdit = classifiedAd.Status != ClassifiedAdStatusType.Draft;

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

        var getBrandByIdSpecification = new GetBrandByIdSpecification(request.BrandId);
        var brand = brandRepository.Get(getBrandByIdSpecification);

        if (brand == null)
        {
            throw new BrandNotFoundException(ErrorMessages.BrandNotFound);
        }
        //else if (brand.CategoryId != request.CategoryId) TODO: Bu kontrolü yapmamız gerekiyor mu?
        //{
        //    throw new CategoryBrandCategoryException(ErrorMessages.CategoryBrandCategoryMismatch);
        //}

        if (request.ModelId.HasValue)
        {
            var hasBrandModelSpecification = new GetBrandModelByIdSpecification(request.ModelId.Value);
            var hasBrandModel = brandModelRepository.Any(hasBrandModelSpecification);

            if (!hasBrandModel)
            {
                throw new BrandModelNotFoundException(ErrorMessages.BrandModelNotFound);
            }
        }

        var metadataFormsSpecification = new GetMetadataFormsByCategoryIdSpecification(request.CategoryId,
            [MetadataFormType.Detail, MetadataFormType.AdditionalDetail], "MetadataType",
            "MetadataType.MetadataValues");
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

        var newEditMetadataList = new List<ClassifiedAdMetadataEdit>();
        var newMetadataList = new List<Metadata>();
        foreach (var formDetail in request.Details)
        {
            var metadataForm = metadataForms.FirstOrDefault(form => form.MetadataTypeId == formDetail.TypeId);
            if(metadataForm == null) continue;
            
            MetadataValue? metadataValue = null;
            if (metadataForm.ControlType == ControlType.Dropdown ||
                metadataForm.ControlType == ControlType.CheckboxGroup)
            {
                metadataValue = metadataForm.MetadataType.MetadataValues.FirstOrDefault(value =>
                    value.MetadataValueId == Guid.Parse(formDetail.Value));
                if (metadataValue == null)
                {
                    throw new DynamicFormValueMissingException(
                        ErrorMessages.DynamicFormValuesAreWrong(metadataForm.Label));
                }
            }

            if (isActiveEdit)
            {
                newEditMetadataList.Add(new ClassifiedAdMetadataEdit(metadataForm.MetadataTypeId,
                    metadataValue?.MetadataValueId, metadataValue == null ? formDetail.Value : null,
                    metadataForm.FormType));
            }
            else
            {
                var metadata = new Metadata(classifiedAd.ClassifiedAdId, metadataForm.MetadataTypeId,
                    metadataValue?.MetadataValueId, metadataValue == null ? formDetail.Value : null,
                    metadataForm.FormType,
                    request.ModifiedBy);
                newMetadataList.Add(metadata);
            }
        }

        //await distributedCache.RemoveAsync(CacheKeys.ClassifiedAdDetail(classifiedAd.ClassifiedAdNumber),
        //    cancellationToken);

        /*if (request.Price.Amount < oldPrice.Amount)
        {
            await bus.Publish(new ClassifiedAdPriceUpdatedEvent(NotificationType.ClassifiedAdPriceChanged,
                    classifiedAd.ClassifiedAdId,
                    classifiedAd.CustomerId, classifiedAd.Price.Amount, request.Price.Amount,
                    classifiedAd.Price.Currency),
                cancellationToken);
        }*/

        if (isActiveEdit)
        {
            
            var classifiedAdEditData = new ClassifiedAdEditData(request.BrandId, request.ModelId, request.CityId,
                request.TownId,
                request.Title, request.Description, request.Price, request.CommunicationPreference,
                newEditMetadataList);
            
            var activeEditSpecification = new GetClassifiedAdEditByClassifiedAdIdSpecification(request.Id, ClassifiedAdChangeStatusType.Draft);
            var activeEdit = classifiedAdEditRepository.Get(activeEditSpecification);
            
            if (activeEdit == null)
            {
                activeEdit = new ClassifiedAdEdit(request.Id, classifiedAdEditData, request.ModifiedBy);
                activeEdit.UpdateStatusType(ClassifiedAdChangeStatusType.Draft);
                classifiedAdEditRepository.Add(activeEdit);
            }
            else
            {
                activeEdit.Update(classifiedAdEditData, ClassifiedAdChangeStatusType.Draft);
                classifiedAdEditRepository.Update(activeEdit);
            }
            
            await classifiedAdEditRepository.SaveAsync(cancellationToken);
        }
        else
        {
            classifiedAd.ChangeBrand(request.BrandId, request.ModifiedBy);
            if (request.ModelId.HasValue)
            {
                classifiedAd.ChangeBrandModel(request.ModelId.Value, request.ModifiedBy);    
            }
            
            classifiedAd.Update(request.Title, request.Description, request.CommunicationPreference, request.CityId, request.TownId, request.CategoryId, request.ModifiedBy);
            var oldPrice = classifiedAd.Price;
            classifiedAd.UpdatePrice(request.Price, request.ModifiedBy);
            classifiedAd.Metadata.Clear();

            classifiedAdRepository.Update(classifiedAd);
            metadataRepository.AddRange(newMetadataList);

            await classifiedAdRepository.SaveAsync(cancellationToken);
        }
    }
}