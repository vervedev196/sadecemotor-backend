using AutoMapper;
using ClassifiedAds.API.Constants;
using ClassifiedAds.API.Exceptions;
using ClassifiedAds.Data.Relational.Interfaces;
using ClassifiedAds.Data.Relational.Specifications.MetadataValues;
using ClassifiedAds.Data.Relational.Specifications.MotorcycleMetadataTypeValues;
using MediatR;

namespace ClassifiedAds.API.Features.MotorcycleMetadataTypeValues.Update;

public class UpdateMotorcycleMetadataTypeValuesRequestHandler(
    IMotorcycleMetadataTypeValueRepository motorcycleMetadataTypeValueRepository,
    IMetadataValueRepository metadataValueRepository,
    IMapper mapper)
    : IRequestHandler<UpdateMotorcycleMetadataTypeValuesRequest>
{
    public async Task Handle(UpdateMotorcycleMetadataTypeValuesRequest request, CancellationToken cancellationToken)
    {
        var getMotorcycleMetadataTypeValuesByIdSpecification =
            new GetMotorcycleMetadataTypeValuesByIdSpecification(request.MotorcycleMetadataTypeValueId);
        var motorcycleMetadataTypeValue =
            motorcycleMetadataTypeValueRepository.Get(getMotorcycleMetadataTypeValuesByIdSpecification);
        if (motorcycleMetadataTypeValue == null)
        {
            throw new MotorcycleMetadataTypeValuesNotFoundException(ErrorMessages.MotorcycleMetadataTypeValuesNotFound);
        }

        var checkIfExistSpecification = new CheckMotorcycleMetadataTypeValuesIfExistSpecification(
            request.MotorcycleMetadataTypeValueId, motorcycleMetadataTypeValue.MotorcycleId,
            motorcycleMetadataTypeValue.MetadataTypeId, request.MetadataValueId);
        var checkIfExist = motorcycleMetadataTypeValueRepository.Any(checkIfExistSpecification);
        if (checkIfExist)
        {
            throw new MotorcycleMetadataTypeValuesAlreadyExistsException(ErrorMessages
                .MotorcycleMetadataTypeValuesAlreadyExists);
        }

        var checkMetadataValueSpecification = new GetMetadataValueByIdSpecification(request.MetadataValueId);
        var checkMetadataValue = metadataValueRepository.Get(checkMetadataValueSpecification);
        if (checkMetadataValue == null)
        {
            throw new MotorcycleMetadataTypeValuesNotFoundException(ErrorMessages.MotorcycleMetadataTypeValuesNotFound);
        }

        if (checkMetadataValue.MetadataTypeId != motorcycleMetadataTypeValue.MetadataTypeId)
        {
            throw new MotorcycleMetadataTypeValuesNotFoundException(ErrorMessages.MotorcycleMetadataTypeValuesNotFound);
        }

        if (request.MetadataValueId != null)
            motorcycleMetadataTypeValue.Update(request.MetadataValueId.Value, request.ModifiedBy);
        motorcycleMetadataTypeValueRepository.Update(motorcycleMetadataTypeValue);

        await motorcycleMetadataTypeValueRepository.SaveAsync(cancellationToken);
    }
}