using AutoMapper;
using ClassifiedAds.API.Constants;
using ClassifiedAds.Data.Relational.Entities;
using ClassifiedAds.Data.Relational.Interfaces;
using ClassifiedAds.API.Exceptions;
using ClassifiedAds.Data.Relational.Specifications.MetadataTypes;
using ClassifiedAds.Data.Relational.Specifications.MetadataValues;
using MediatR;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Features.MetadataValues.Create;

public class CreateMetadataValueRequestHandler(IMetadataTypeRepository metadataTypeRepository, IMetadataValueRepository metadataValueRepository, IMapper mapper) : IRequestHandler<CreateMetadataValueRequest, Response<CreateMetadataValueResponse>>
{
    public async Task<Response<CreateMetadataValueResponse>> Handle(CreateMetadataValueRequest request, CancellationToken cancellationToken)
    {
        var metadataTypeSpecification = new GetMetadataTypeByIdSpecification(request.MetadataTypeId);
        var metadataType = metadataTypeRepository.Get(metadataTypeSpecification);

        if (metadataType == null)
        {
            throw new MetadataTypeNotFoundException(ErrorMessages.MetadataTypeNotFound);
        }

        var hasMetadataValueSpecification = new GetMetadataValueByValueAndTypeIdSpecification(request.MetadataTypeId, request.Value);
        var hasMetadataValue = metadataValueRepository.Any(hasMetadataValueSpecification);

        if (hasMetadataValue)
        {
            throw new MetadataValueAlreadyExistsException(ErrorMessages.MetadataValueAlreadyExists);
        }

        var metadataValue = new MetadataValue(request.MetadataTypeId, request.Value, request.Order);
        metadataValueRepository.Add(metadataValue);
        await metadataValueRepository.SaveAsync(cancellationToken);

        var result = mapper.Map<CreateMetadataValueResponse>(metadataValue);
        var response = new Response<CreateMetadataValueResponse>(result);

        return response;
    }
}