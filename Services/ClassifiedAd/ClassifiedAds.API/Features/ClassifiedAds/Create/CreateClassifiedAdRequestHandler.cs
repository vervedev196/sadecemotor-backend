using AutoMapper;
using ClassifiedAds.API.Constants;
using ClassifiedAds.Data.Relational.Entities;
using ClassifiedAds.Data.Relational.Interfaces;
using ClassifiedAds.Data.Relational.Enums;
using ClassifiedAds.API.Exceptions;
using ClassifiedAds.Data.Relational.Specifications.BrandModels;
using ClassifiedAds.Data.Relational.Specifications.Brands;
using ClassifiedAds.Data.Relational.Specifications.Categories;
using ClassifiedAds.Data.Relational.Specifications.Cities;
using ClassifiedAds.Data.Relational.Specifications.MetadataForms;
using ClassifiedAds.Data.Relational.Specifications.Towns;
using MassTransit;
using MediatR;
using SadeceMotor.Shared.Contracts.ClassifiedAd.ClassifiedAds;
using SadeceMotor.Shared.Enums;

namespace ClassifiedAds.API.Features.ClassifiedAds.Create;

public class CreateClassifiedAdRequestHandler(
    IBrandRepository brandRepository,
    IBrandPoolRepository brandPoolRepository,
    IBrandModelRepository brandModelRepository,
    ICategoryRepository categoryRepository,
    IClassifiedAdRepository classifiedAdRepository,
    ICityRepository cityRepository,
    ITownRepository townRepository,
    IMetadataRepository metadataRepository,
    IMetadataFormRepository metadataFormRepository,
    IMapper mapper,
    IBus bus
) : IRequestHandler<CreateClassifiedAdRequest, SadeceMotor.Shared.Models.Response<CreateClassifiedAdResponse>>
{
    public async Task<SadeceMotor.Shared.Models.Response<CreateClassifiedAdResponse>> Handle(CreateClassifiedAdRequest request, CancellationToken cancellationToken)
    {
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

        var classifiedAd = new ClassifiedAd(request.CustomerId, request.CategoryId, request.Price, request.Title,
            request.Description, request.CreatedBy);

        if (!string.IsNullOrEmpty(request.Device))
        {
            classifiedAd.SetDevice(request.Device);
        }

        var hasBrandSpecification = new GetBrandByIdSpecification(request.BrandId);
        var hasBrand = brandRepository.Any(hasBrandSpecification);

        if (!hasBrand)
        {
            throw new BrandNotFoundException(ErrorMessages.BrandNotFound);
        }

        classifiedAd.AddBrand(request.BrandId, request.CreatedBy);

        if (request.ModelId.HasValue)
        {
            var hasBrandModelSpecification = new GetBrandModelByIdSpecification(request.ModelId.Value);
            var hasBrandModel = brandModelRepository.Any(hasBrandModelSpecification);

            if (!hasBrandModel)
            {
                throw new BrandModelNotFoundException(ErrorMessages.BrandModelNotFound);
            }

            classifiedAd.AddBrandModel(request.ModelId.Value, request.CreatedBy);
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
                var selectedFormTypes = request.Details.Select(form => form.TypeId).ToList();
                var exceptedForms = requiredForms.ExceptBy(selectedFormTypes, form => form.MetadataTypeId).ToList();
                if (exceptedForms.Count != 0)
                {
                    var labels = string.Join(",", exceptedForms.Select(form => form.Label).ToList());
                    throw new DynamicFormValueMissingException(ErrorMessages.DynamicFormValuesAreRequired(labels));
                }
            }
        }


        classifiedAd.AddLocation(request.CityId, request.TownId, request.CreatedBy);
        classifiedAd.SetCommunicationPreference(request.CommunicationPreference);
        classifiedAdRepository.Add(classifiedAd);

        foreach (var formDetail in request.Details)
        {
            var metadataForm = metadataForms.FirstOrDefault(form => form.MetadataTypeId == formDetail.TypeId);
            if(metadataForm == null) continue;
            
            MetadataValue? metadataValue = null;
            if (metadataForm.ControlType is ControlType.Dropdown or ControlType.CheckboxGroup)
            {
                metadataValue = metadataForm.MetadataType.MetadataValues.FirstOrDefault(value =>
                    value.MetadataValueId == Guid.Parse(formDetail.Value));
                if (metadataValue == null)
                {
                    throw new DynamicFormValueMissingException(
                        ErrorMessages.DynamicFormValuesAreWrong(metadataForm.Label));
                }

                var metadata = new Metadata(classifiedAd.ClassifiedAdId, metadataForm.MetadataTypeId,
                    metadataValue?.MetadataValueId, null, metadataForm.FormType, request.CreatedBy);
                metadataRepository.Add(metadata);
            }
            else
            {
                CheckFormControlType(metadataForm, formDetail);

                var metadata = new Metadata(classifiedAd.ClassifiedAdId, metadataForm.MetadataTypeId,
                    metadataValue?.MetadataValueId, formDetail.Value, metadataForm.FormType, request.CreatedBy);
                metadataRepository.Add(metadata);
            }
        }

        if (!string.IsNullOrWhiteSpace(request.NewBrandName))
        {
            var brandPool = new BrandPool(classifiedAd.ClassifiedAdId, request.NewBrandName);
            brandPoolRepository.Add(brandPool);
        }

        await classifiedAdRepository.SaveAsync(cancellationToken);
        var result = mapper.Map<CreateClassifiedAdResponse>(classifiedAd);
        var response = new SadeceMotor.Shared.Models.Response<CreateClassifiedAdResponse>(result);

        await bus.Publish(
            new ClassifiedAdCreatedEvent(NotificationType.ClassifiedAdCreated, classifiedAd.ClassifiedAdId,
                classifiedAd.CustomerId), cancellationToken);

        return response;
    }

    private static void CheckFormControlType(MetadataForm metadataForm, DynamicFormDetail formDetail)
    {
        switch (metadataForm.ControlType)
        {
            case ControlType.NumberInput:
            {
                var isNumber = int.TryParse(formDetail.Value, out var value);
                if (!isNumber)
                {
                    throw new DynamicFormValueMissingException(
                        ErrorMessages.DynamicFormValuesAreWrong(metadataForm.Label));
                }

                formDetail.Value = value.ToString();
                break;
            }
            case ControlType.DateTime:
            {
                var isDate = DateTime.TryParse(formDetail.Value, out _);
                if (!isDate)
                {
                    throw new DynamicFormValueMissingException(
                        ErrorMessages.DynamicFormValuesAreWrong(metadataForm.Label));
                }

                break;
            }
        }
    }
}