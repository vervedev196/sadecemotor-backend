using AutoMapper;
using ClassifiedAds.API.Constants;
using ClassifiedAds.Data.Relational.Interfaces;
using ClassifiedAds.API.Exceptions;
using ClassifiedAds.Data.Relational.Specifications.MetadataTypeGroups;
using ClassifiedAds.Data.Relational.Specifications.MetadataTypes;
using MediatR;

namespace ClassifiedAds.API.Features.MetadataTypeGroups.Delete;

public class DeleteMetadataTypeGroupRequestHandler(
    IMetadataTypeGroupRepository metadataTypeGroupRepository,
    IMetadataTypeRepository metadataTypeRepository,
    IMapper mapper) : IRequestHandler<DeleteMetadataTypeGroupRequest>
{
    public async Task Handle(DeleteMetadataTypeGroupRequest request, CancellationToken cancellationToken)
    {
        var metadataTypeGroupSpecification = new GetMetadataTypeGroupsByIdSpecification(request.MetadataTypeGroupId);
        var metadataTypeGroup = metadataTypeGroupRepository.Get(metadataTypeGroupSpecification);

        if (metadataTypeGroup == null)
        {
            throw new MetadataTypeGroupNotFoundException(ErrorMessages.MetadataTypeGroupNotFound);
        }

        var checkMetadataTypeUsageSpecification =
            new GetMetadataTypeByGroupIdSpecifitacion(request.MetadataTypeGroupId);
        var checkMetadataTypeUsageForMetadataTypeGroup =
            metadataTypeRepository.Any(checkMetadataTypeUsageSpecification);

        if (checkMetadataTypeUsageForMetadataTypeGroup)
            throw new MetadataTypeGroupIsUsingException(ErrorMessages.MetadataTypeGroupIsUsingNotBeDeleted);

        metadataTypeGroupRepository.Remove(metadataTypeGroup);
        await metadataTypeGroupRepository.SaveAsync(cancellationToken);
    }
}