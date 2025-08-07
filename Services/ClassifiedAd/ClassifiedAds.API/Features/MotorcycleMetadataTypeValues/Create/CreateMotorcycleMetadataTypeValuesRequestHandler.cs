using AutoMapper;
using ClassifiedAds.API.Constants;
using ClassifiedAds.API.Exceptions;
using ClassifiedAds.Data.Relational.Entities;
using ClassifiedAds.Data.Relational.Enums;
using ClassifiedAds.Data.Relational.Interfaces;
using ClassifiedAds.Data.Relational.Specifications.MetadataForms;
using ClassifiedAds.Data.Relational.Specifications.MetadataValues;
using ClassifiedAds.Data.Relational.Specifications.MotorcycleMetadataTypeValues;
using ClassifiedAds.Data.Relational.Specifications.Motorcycles;
using MediatR;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Features.MotorcycleMetadataTypeValues.Create;

public class CreateMotorcycleMetadataTypeValuesRequestHandler(
    IMotorcycleMetadataTypeValueRepository motorcycleMetadataTypeValueRepository,
    IMetadataFormRepository metadataFormRepository,
    IMetadataValueRepository metadataValueRepository,
    IMotorcycleRepository motorcycleRepository)
    : IRequestHandler<CreateMotorcycleMetadataTypeValuesRequest>
{
    public async Task Handle(
        CreateMotorcycleMetadataTypeValuesRequest request, CancellationToken cancellationToken)
    {
        var checkMotorcycleSpecification = new GetMotorcyclesSpecification(request.MotorcycleId);
        var checkMotorcycle = motorcycleRepository.Any(checkMotorcycleSpecification);
        if (checkMotorcycle == false)
        {
            throw new MotorcycleMetadataTypeValuesNotFoundException(ErrorMessages
                .MotorcycleMetadataTypeValuesNotFound);
        }
        
        var checkMetadataTypeInFormSpecifications =
            new GetMetadataFormsSpecification(CategoryType.Motorcycle, MetadataFormType.Comparison);
        var checkMetadataForms = metadataFormRepository.GetAll(checkMetadataTypeInFormSpecifications).ToList();
        if (checkMetadataForms == null)
        {
            throw new MotorcycleMetadataTypeValuesNotFoundException(ErrorMessages
                .MotorcycleMetadataTypeValuesNotFound);
        }
        
        foreach (var value in request.Values)
        {
            if(!checkMetadataForms.Any(a =>a.MetadataTypeId == value.MetadataTypeId))
            {
                throw new MotorcycleMetadataTypeValuesNotFoundException(ErrorMessages
                    .MotorcycleMetadataTypeValuesNotFound);
            }
            
            var metadataValueSpecification =
                new GetMetadataValueByIdSpecification(value.MetadataValueId,
                    value.MetadataTypeId);
            var metadataValue = metadataValueRepository.Get(metadataValueSpecification);

            if (metadataValue == null || metadataValue.MetadataTypeId != value.MetadataTypeId)
            {
                throw new MotorcycleMetadataTypeValuesNotFoundException(ErrorMessages
                    .MotorcycleMetadataTypeValuesNotFound);
            }
      
            var checkTypeAndTypeValueSpecification =
                new CheckMotorcycleMetadataTypeValuesSpecification(request.MotorcycleId, value.MetadataTypeId);
            var motorcycleMetadataTypeValue = motorcycleMetadataTypeValueRepository.Get(checkTypeAndTypeValueSpecification);
            if (motorcycleMetadataTypeValue == null)
            {
                motorcycleMetadataTypeValue = new MotorcycleMetadataTypeValue(request.MotorcycleId,
                    value.MetadataTypeId, value.MetadataValueId, request.CreatedBy);
                motorcycleMetadataTypeValueRepository.Add(motorcycleMetadataTypeValue);
            }
            else
            {
                motorcycleMetadataTypeValue.Update(value.MetadataValueId, request.CreatedBy);
            }
        }
        
        await motorcycleMetadataTypeValueRepository.SaveAsync(cancellationToken);
    }
}