using AutoMapper;
using ClassifiedAds.API.Constants;
using ClassifiedAds.Data.Relational.Interfaces;
using ClassifiedAds.API.Exceptions;
using ClassifiedAds.Data.Relational.Specifications.Metadatas;
using ClassifiedAds.Data.Relational.Specifications.MetadataValues;
using ClassifiedAds.Data.Relational.Specifications.MotorcycleMetadata;
using MediatR;

namespace ClassifiedAds.API.Features.MetadataValues.Delete;

public class DeleteMetadataValueRequestHandler(IMetadataValueRepository metadataValueRepository, IMetadataRepository metadataRepository, IMotorcycleMetadataTypeValueRepository motorcycleMetadataTypeValueRepository, IMapper mapper) : IRequestHandler<DeleteMetadataValueRequest>
{
    public async Task Handle(DeleteMetadataValueRequest request, CancellationToken cancellationToken)
    {
        var metadataValueSpecification = new GetMetadataValueByIdSpecification(request.MetadataValueId);
        var metadataValue = metadataValueRepository.Get(metadataValueSpecification);
        
        if (metadataValue == null)
        {
            throw new MetadataValueNotFoundException(ErrorMessages.MetadataValueNotFound);
        }

        var checkMetadataUsageForMetadataSpecification = new GetMetadataByValueIdSpecification(request.MetadataValueId);
        var checkMetadataUsageForMetadata = metadataRepository.Any(checkMetadataUsageForMetadataSpecification);
        
        if(checkMetadataUsageForMetadata)
            throw new MetadataValueIsUsingException(ErrorMessages.MetadataValueIsUsingNotBeDeleted);
        
        var checkMetadataUsageForMotorcycleMetadataTypeValueSpecification = new GetMotorcycleMetadataByValueIdSpecification(request.MetadataValueId);
        var checkMetadataUsageForMotorcycleMetadataTypeValue = motorcycleMetadataTypeValueRepository.Any(checkMetadataUsageForMotorcycleMetadataTypeValueSpecification);
        
        if(checkMetadataUsageForMotorcycleMetadataTypeValue)
            throw new MetadataValueIsUsingException(ErrorMessages.MetadataValueIsUsingNotBeDeleted);
        
        metadataValue.Delete(request.DeletedBy);
        metadataValueRepository.Update(metadataValue);
        await metadataValueRepository.SaveAsync(cancellationToken);
    }
}