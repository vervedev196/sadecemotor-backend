using AutoMapper;
using ClassifiedAds.API.Constants;
using ClassifiedAds.Data.Relational.Entities;
using ClassifiedAds.Data.Relational.Interfaces;
using ClassifiedAds.API.Exceptions;
using ClassifiedAds.Data.Relational.Enums;
using ClassifiedAds.Data.Relational.Specifications.MetadataForms;
using ClassifiedAds.Data.Relational.Specifications.MetadataTypes;
using MediatR;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Features.MetadataForms.Create;

public class CreateMetadataFormRequestHandler(IMetadataTypeRepository metadataTypeRepository, IMetadataFormRepository metadataFormRepository, IMapper mapper) : IRequestHandler<CreateMetadataFormRequest, Response<CreateMetadataFormResponse>>
{
    public async Task<Response<CreateMetadataFormResponse>> Handle(CreateMetadataFormRequest request, CancellationToken cancellationToken)
    {
        var metadataSpecification = new GetMetadataTypeByIdSpecification(request.MetadataTypeId, "MetadataValues");
        var metadataType = metadataTypeRepository.Get(metadataSpecification);

        if (metadataType == null)
        {
            throw new MetadataTypeNotFoundException(ErrorMessages.MetadataTypeNotFound);
        }

        var metadataFormSpecification = new GetMetadataFormByNameSpecification(request.CategoryId, request.FormType, request.Label);
        var metadataForm = metadataFormRepository.Get(metadataFormSpecification);

        if (metadataForm != null)
        {
            throw new MetadataFormAlreadyExistsException(ErrorMessages.MetadataFormAlreadyExists);
        }

        if (metadataType.MetadataValues.Any() && request.ControlType != ControlType.Dropdown)
        {
            throw new MetadataFormControlTypeMustBeDropdownException(ErrorMessages.MetadataFormControlTypeMustBeDropdown);
        }

        metadataForm = new MetadataForm(request.MetadataTypeId, request.CategoryId, request.Order, request.Label, request.Placeholder, request.FormType, request.ControlType, request.MultipleSelection, request.Required, request.Filterable);
        if (request.ValidationRules != null)
        {
            metadataForm.AddValidationRule(request.ValidationRules);
        }

        if (!string.IsNullOrWhiteSpace(request.Mask))
        {
            metadataForm.ChangeMask(request.Mask, request.MaskType);
        }
        

        metadataFormRepository.Add(metadataForm);
        await metadataFormRepository.SaveAsync(cancellationToken);

        var result = mapper.Map<CreateMetadataFormResponse>(metadataForm);
        var response = new Response<CreateMetadataFormResponse>(result);

        return response;
    }
}