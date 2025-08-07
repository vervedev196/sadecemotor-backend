using AutoMapper;
using ClassifiedAds.API.Constants;
using ClassifiedAds.Data.Relational.Entities;
using ClassifiedAds.Data.Relational.Interfaces;
using ClassifiedAds.API.Exceptions;
using ClassifiedAds.Data.Relational.Specifications.MetadataTypes;
using ClassifiedAds.Data.Relational.Specifications.MetadataValues;
using MediatR;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Features.MetadataValues.Update;

public class UpdateMetadataValueRequestHandler(IMetadataTypeRepository metadataTypeRepository, IMetadataValueRepository metadataValueRepository, IMapper mapper) : IRequestHandler<UpdateMetadataValueRequest>
{
    public async Task Handle(UpdateMetadataValueRequest request, CancellationToken cancellationToken)
    {
        var hasMetadataValueSpecification = new GetMetadataValueByValueSpecification(request.MetadataValueId, request.Value);
        var hasMetadataValue = metadataValueRepository.Any(hasMetadataValueSpecification);

        if (hasMetadataValue)
        {
            throw new MetadataValueAlreadyExistsException(ErrorMessages.MetadataValueAlreadyExists);
        }

        var metadataValueSpecification = new GetMetadataValueByIdSpecification(request.MetadataValueId);
        var metadataValue = metadataValueRepository.Get(metadataValueSpecification);
        
        metadataValue.Update(request.Value, request.Order);
        metadataValueRepository.Update(metadataValue);
        await metadataValueRepository.SaveAsync(cancellationToken);
    }
}