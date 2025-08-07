using ClassifiedAds.API.Constants;
using ClassifiedAds.Data.Relational.Entities;
using ClassifiedAds.Data.Relational.Interfaces;
using ClassifiedAds.Data.Relational.Enums;
using ClassifiedAds.API.Exceptions;
using ClassifiedAds.Data.Relational.Specifications.Categories;
using ClassifiedAds.Data.Relational.Specifications.MetadataForms;
using MediatR;

namespace ClassifiedAds.API.Features.ClassifiedAds.CheckMetadata;

public class CheckMetadataRequestHandler(
    ICategoryRepository categoryRepository,
    IMetadataFormRepository metadataFormRepository
) : IRequestHandler<CheckMetadataRequest>
{
    public async Task Handle(CheckMetadataRequest request, CancellationToken cancellationToken)
    {
        var hasCategorySpecification = new GetCategoryByIdSpecification(request.CategoryId);
        var hasCategory = categoryRepository.Any(hasCategorySpecification);

        if (!hasCategory)
        {
            throw new CategoryNotFoundException(ErrorMessages.CategoryNotFound);
        }

        var metadataFormsSpecification = new GetMetadataFormsByCategoryIdSpecification(request.CategoryId,
            [MetadataFormType.Detail, MetadataFormType.AdditionalDetail], "MetadataType",
            "MetadataType.MetadataValues", "MetadataType.MetadataTypeConfig");
        var metadataForms = metadataFormRepository.GetAll(metadataFormsSpecification).ToList();


        if (metadataForms.Count != 0)
        {
            var requiredForms = metadataForms.Where(form => form.Required).ToList();
            if (requiredForms.Count != 0)
            {
                var selectedFormTypes = request.Details.Select(form => form.TypeId).ToList();
                var exceptedForms = requiredForms.ExceptBy(selectedFormTypes, form => form.MetadataTypeId).ToList();
                if (exceptedForms.Count != 0 && request.FormType != MetadataControlType.Detail)
                {
                    var labels = string.Join(",", exceptedForms.Select(form => form.Label).ToList());
                    throw new DynamicFormValueMissingException(ErrorMessages.DynamicFormValuesAreRequired(labels));
                }
            }
        }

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
            }
            else
            {
                if (request.FormType != MetadataControlType.Detail)
                {
                    CheckFormControlType(metadataForm, formDetail);
                }
            }
        }

        KilometerCheckForUsedVehicle(metadataForms, request);
        CheckRegulativeRulesForNewVehicle(metadataForms, request);
        CheckUsedSparePartsConditionMetadata(metadataForms, request);
    }

    private void CheckRegulativeRulesForNewVehicle(List<MetadataForm> metadataForms, CheckMetadataRequest request)
    {
        var usageConditionFormDetail = metadataForms.FirstOrDefault(form =>
            form.MetadataType?.MetadataTypeConfig?.ConstantType == MetadataConstantType.MotorcycleUsageCondition);
        if (usageConditionFormDetail == null)
        {
            return;
        }

        var requestUsageConditionMetadataType =
            request.Details.FirstOrDefault(detail => detail.TypeId == usageConditionFormDetail.MetadataTypeId);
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
                    request.Details.FirstOrDefault(detail => detail.TypeId == kmFormDetail.MetadataTypeId);
                const int maxKm = 0;
                var km = int.Parse(requestKmMetadataType.Value);
                if (km > maxKm)
                {
                    throw new DynamicFormValueMissingException(ErrorMessages.YouCannotSellNewVehicleWithUsedStatus);
                }
            }
        }
    }

    private void KilometerCheckForUsedVehicle(List<MetadataForm> metadataForms, CheckMetadataRequest request)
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
            request.Details.FirstOrDefault(detail => detail.TypeId == targetMetadataTypeValue.MetadataTypeId);
        if (vehicleStatusMetadataType?.Value == targetMetadataTypeValue.MetadataValueId.ToString())
        {
            return;
        }

        var kmFormDetail = metadataForms.FirstOrDefault(form =>
            form.MetadataType.MetadataTypeConfig.ConstantType == MetadataConstantType.Kilometer);
        if (kmFormDetail != null)
        {
            var requestKmMetadataType =
                request.Details.FirstOrDefault(detail => detail.TypeId == kmFormDetail.MetadataTypeId);
            const int minKm = 6000;
            var km = int.Parse(requestKmMetadataType.Value);
            if (km < minKm)
            {
                throw new DynamicFormValueMissingException(ErrorMessages.ClassifiedRegularityError);
            }
        }
    }

    private void CheckUsedSparePartsConditionMetadata(List<MetadataForm> metadataForms, CheckMetadataRequest request)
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
            request.Details.FirstOrDefault(detail => detail.TypeId == metadataForm.MetadataTypeId);
        var sparePartsValueId = metadataForm.MetadataType.MetadataValues.FirstOrDefault(f =>
            f.Value == "Evet")?.MetadataValueId;
        
        var requestStatusMetadataType =
            request.Details.FirstOrDefault(detail => detail.TypeId == targetMetadataTypeValue.MetadataTypeId);
        var valueId = targetMetadataTypeValue.MetadataType.MetadataValues.FirstOrDefault(f =>
            f.Value == "Sıfır")?.MetadataValueId;
        
        if (sparePartsValueId.ToString() == requestSparePartsMetadataType?.Value && valueId.ToString() == requestStatusMetadataType?.Value)
        {
            throw new UsedSparePartsConditionNotAllowedException(ErrorMessages.UsedSparePartsConditionNotAllowed);
        }
    }

    private static void CheckFormControlType(MetadataForm metadataForm, CheckMetadataDynamicFormDetail formDetail)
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