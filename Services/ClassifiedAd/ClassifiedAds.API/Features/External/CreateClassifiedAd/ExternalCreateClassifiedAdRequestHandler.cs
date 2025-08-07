using AutoMapper;
using ClassifiedAds.API.Constants;
using ClassifiedAds.API.Exceptions;
using ClassifiedAds.API.Features.ClassifiedAds.CheckMetadata;
using ClassifiedAds.API.Features.ClassifiedAds.Create;
using ClassifiedAds.Data.Relational.Entities;
using ClassifiedAds.Data.Relational.Enums;
using ClassifiedAds.Data.Relational.Interfaces;
using ClassifiedAds.Data.Relational.Specifications.BrandModels;
using ClassifiedAds.Data.Relational.Specifications.Brands;
using ClassifiedAds.Data.Relational.Specifications.Categories;
using ClassifiedAds.Data.Relational.Specifications.Cities;
using ClassifiedAds.Data.Relational.Specifications.MetadataForms;
using ClassifiedAds.Data.Relational.Specifications.Towns;
using ClassifiedAds.Data.Relational.ValueObjects;
using MassTransit;
using MediatR;
using SadeceMotor.Shared.Contracts.ClassifiedAd.ClassifiedAds;
using SadeceMotor.Shared.Enums;
using SadeceMotor.Shared.Services;

namespace ClassifiedAds.API.Features.External.CreateClassifiedAd;

public class ExternalCreateClassifiedAdRequestHandler(
    IBrandRepository brandRepository,
    IBrandModelRepository brandModelRepository,
    ICategoryRepository categoryRepository,
    IClassifiedAdRepository classifiedAdRepository,
    ICityRepository cityRepository,
    ITownRepository townRepository,
    IMetadataRepository metadataRepository,
    IMetadataFormRepository metadataFormRepository,
    IMapper mapper,
    IBus bus
    ) : IRequestHandler<ExternalCreateClassifiedAdRequest, SadeceMotor.Shared.Models.Response<ExternalCreateClassifiedAdResponse>>
{
    public async Task<SadeceMotor.Shared.Models.Response<ExternalCreateClassifiedAdResponse>> Handle(ExternalCreateClassifiedAdRequest request, CancellationToken cancellationToken)
    {
        var hasCategorySpecification = new GetCategoryByIdSpecification(request.CategoryId);
        var hasCategory = categoryRepository.Any(hasCategorySpecification);

        if (!hasCategory)
        {
            throw new CategoryNotFoundException(ErrorMessages.CategoryNotFound);
        }

        CheckMetadata(request.CategoryId, request.Details, MetadataControlType.Detail);
        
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

        var classifiedAdAccount = await IdentityGrpcClient.GetAccountsSummaryByEmail(request.AccountEmail);

        if (string.IsNullOrEmpty(classifiedAdAccount?.AccountId))
        {
            throw new AccountNotFoundException(ErrorMessages.AccountNotFound);
        }
        
        var classifiedAd = new ClassifiedAd(Guid.Parse(classifiedAdAccount.AccountId), request.CategoryId, new Money(request.Amount), request.Title,
            request.Description, request.CreatedBy);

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
        classifiedAd.ChangeStatus(request.Status, "External create", request.CreatedBy); 
        
        classifiedAdRepository.Add(classifiedAd);

        foreach (var formDetail in request.Details)
        {
            var metadataForm = metadataForms.First(form => form.MetadataTypeId == formDetail.TypeId);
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

        await classifiedAdRepository.SaveAsync(cancellationToken);
        var result = mapper.Map<ExternalCreateClassifiedAdResponse>(classifiedAd);
        var response = new SadeceMotor.Shared.Models.Response<ExternalCreateClassifiedAdResponse>(result);

        await bus.Publish(
            new ClassifiedAdCreatedEvent(NotificationType.ClassifiedAdCreated, classifiedAd.ClassifiedAdId,
                classifiedAd.CustomerId), cancellationToken);

        return response;
    }
    
    private static void CheckFormControlType(MetadataForm metadataForm, ExternalClassifiedAdCreateDynamicFormDetail formDetail)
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

    private void CheckMetadata(Guid categoryId, List<ExternalClassifiedAdCreateDynamicFormDetail> details, MetadataControlType formType)
    {
        var metadataFormsSpecification = new GetMetadataFormsByCategoryIdSpecification(categoryId,
            [MetadataFormType.Detail, MetadataFormType.AdditionalDetail], "MetadataType",
            "MetadataType.MetadataValues", "MetadataType.MetadataTypeConfig");
        var metadataForms = metadataFormRepository.GetAll(metadataFormsSpecification).ToList();

        if (metadataForms.Count != 0)
        {
            var requiredForms = metadataForms.Where(form => form.Required).ToList();
            if (requiredForms.Count != 0)
            {
                var selectedFormTypes = details.Select(form => form.TypeId).ToList();
                var exceptedForms = requiredForms.ExceptBy(selectedFormTypes, form => form.MetadataTypeId).ToList();
                if (exceptedForms.Count != 0 && formType != MetadataControlType.Detail)
                {
                    var labels = string.Join(",", exceptedForms.Select(form => form.Label).ToList());
                    throw new DynamicFormValueMissingException(ErrorMessages.DynamicFormValuesAreRequired(labels));
                }
            }
        }

        foreach (var formDetail in details)
        {
            var metadataForm = metadataForms.FirstOrDefault(form => form.MetadataTypeId == formDetail.TypeId);
            
            if(metadataForm == null)
            {
                throw new DynamicFormValueNotFoundException(ErrorMessages.DynamicFormValuesAreRequired(metadataForm.Label));
            }
            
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
            }
            else
            {
                if (formType != MetadataControlType.Detail)
                {
                    CheckFormControlType(metadataForm, formDetail);
                }
            }
        }

        KilometerCheckForUsedVehicle(metadataForms, details);
        CheckRegulativeRulesForNewVehicle(metadataForms, details);
        CheckUsedSparePartsConditionMetadata(metadataForms, details);
    }
    
    private void CheckRegulativeRulesForNewVehicle(List<MetadataForm> metadataForms, List<ExternalClassifiedAdCreateDynamicFormDetail> details)
    {
        var usageConditionFormDetail = metadataForms.FirstOrDefault(form =>
            form.MetadataType?.MetadataTypeConfig?.ConstantType == MetadataConstantType.MotorcycleUsageCondition);
        if (usageConditionFormDetail == null)
        {
            return;
        }

        var requestUsageConditionMetadataType =
            details.FirstOrDefault(detail => detail.TypeId == usageConditionFormDetail.MetadataTypeId);
        if (requestUsageConditionMetadataType == null)
        {
            throw new DynamicFormValueMissingException(
                ErrorMessages.DynamicFormValuesAreRequired(usageConditionFormDetail.Label));
        }

        var conditionalValue =
            usageConditionFormDetail.MetadataType.MetadataValues.FirstOrDefault(value => value.Value == "Yeni");
        if (Guid.Parse(requestUsageConditionMetadataType.Value) == conditionalValue.MetadataValueId)
        {
            var kmFormDetail = metadataForms.FirstOrDefault(form =>
                form.MetadataType.MetadataTypeConfig.ConstantType == MetadataConstantType.Kilometer);
            if (kmFormDetail != null)
            {
                var requestKmMetadataType =
                    details.FirstOrDefault(detail => detail.TypeId == kmFormDetail.MetadataTypeId);
                const int maxKm = 0;
                var km = int.Parse(requestKmMetadataType.Value);
                if (km > maxKm)
                {
                    throw new DynamicFormValueMissingException(ErrorMessages.YouCannotSellNewVehicleWithUsedStatus);
                }
            }
        }
        /*else
        {
            var inspectipnDateFormDetail = metadataForms.FirstOrDefault(form =>
                form.MetadataType?.MetadataTypeConfig != null && form.MetadataType.MetadataTypeConfig.ConstantType ==
                MetadataConstantType.VehicleInspectionDate);
            if (inspectipnDateFormDetail == null)
                throw new DynamicFormValueMissingException(
                    ErrorMessages.DynamicFormValuesAreRequired(inspectipnDateFormDetail.Label));
            var requestInspectionDateMetadataType =
                details.FirstOrDefault(detail => detail.TypeId == inspectipnDateFormDetail.MetadataTypeId);
            if (requestInspectionDateMetadataType == null || (requestInspectionDateMetadataType != null &&
                                                              string.IsNullOrEmpty(requestInspectionDateMetadataType
                                                                  .Value)))
            {
                throw new DynamicFormValueMissingException(
                    ErrorMessages.DynamicFormValuesAreRequired(inspectipnDateFormDetail.Label));
            }
        }*/
    }

    private void KilometerCheckForUsedVehicle(List<MetadataForm> metadataForms, List<ExternalClassifiedAdCreateDynamicFormDetail> details)
    {
        var metadataForm = metadataForms.FirstOrDefault(form =>
            form.MetadataType.MetadataValues.Any(value => value.Value == "İkinci el"));
        if (metadataForm == null)
        {
            return;
        }

        var targetMetadataTypeValue =
            metadataForms.FirstOrDefault(f => f.Label == "Araç Durumu")?.MetadataType.MetadataValues
                .FirstOrDefault(v => v.Value == "Yeni");

        if (targetMetadataTypeValue == null)
        {
            throw new DynamicFormValueMissingException(ErrorMessages.ClassifiedRegularityConfigurationError);
        }

        var vehicleStatusMetadataType =
            details.FirstOrDefault(detail => detail.TypeId == targetMetadataTypeValue.MetadataTypeId);
        if (vehicleStatusMetadataType.Value == targetMetadataTypeValue.MetadataValueId.ToString())
        {
            return;
        }

        var kmFormDetail = metadataForms.FirstOrDefault(form =>
            form.MetadataType.MetadataTypeConfig.ConstantType == MetadataConstantType.Kilometer);
        if (kmFormDetail != null)
        {
            var requestKmMetadataType =
                details.FirstOrDefault(detail => detail.TypeId == kmFormDetail.MetadataTypeId);
            const int minKm = 6000;
            var km = int.Parse(requestKmMetadataType.Value);
            if (km < minKm)
            {
                throw new DynamicFormValueMissingException(ErrorMessages.ClassifiedRegularityError);
            }
        }
    }

    private void CheckUsedSparePartsConditionMetadata(List<MetadataForm> metadataForms, List<ExternalClassifiedAdCreateDynamicFormDetail> details)
    {
        var metadataForm = metadataForms.FirstOrDefault(form =>
            form.MetadataType?.MetadataTypeConfig != null && form.MetadataType.MetadataTypeConfig.ConstantType == MetadataConstantType.UsedSparePartsCondition);
        if (metadataForm == null)
        {
            return;
        }

        var targetMetadataTypeValue =
            metadataForms.FirstOrDefault(form =>
                form.MetadataType?.MetadataTypeConfig != null && form.MetadataType.MetadataTypeConfig.ConstantType == MetadataConstantType.Status);

        if (targetMetadataTypeValue == null)
        {
            return;
        }

        var requestSparePartsMetadataType =
            details.FirstOrDefault(detail => detail.TypeId == metadataForm.MetadataTypeId);
        var sparePartsValueId = metadataForm.MetadataType.MetadataValues.FirstOrDefault(f =>
            f.Value == "Evet")?.MetadataValueId;
        
        var requestStatusMetadataType =
            details.FirstOrDefault(detail => detail.TypeId == targetMetadataTypeValue.MetadataTypeId);
        var valueId = targetMetadataTypeValue.MetadataType.MetadataValues.FirstOrDefault(f =>
            f.Value == "Sıfır")?.MetadataValueId;
        
        if (sparePartsValueId.ToString() == requestSparePartsMetadataType.Value && valueId.ToString() == requestStatusMetadataType.Value)
        {
            throw new UsedSparePartsConditionNotAllowedException(ErrorMessages.UsedSparePartsConditionNotAllowed);
        }
    }
}