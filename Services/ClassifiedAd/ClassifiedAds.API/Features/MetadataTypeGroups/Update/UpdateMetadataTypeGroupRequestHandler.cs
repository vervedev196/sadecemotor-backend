using AutoMapper;
using ClassifiedAds.API.Constants;
using ClassifiedAds.Data.Relational.Entities;
using ClassifiedAds.Data.Relational.Interfaces;
using ClassifiedAds.API.Exceptions;
using ClassifiedAds.Data.Relational.Specifications.MetadataTypes;
using ClassifiedAds.Data.Relational.Specifications.MetadataTypeGroups;
using MediatR;

namespace ClassifiedAds.API.Features.MetadataTypeGroups.Update;

public class UpdateMetadataTypeGroupRequestHandler(IMetadataTypeGroupRepository metadataTypeGroupRepository, IMapper mapper) : IRequestHandler<UpdateMetadataTypeGroupRequest>
{
    public async Task Handle(UpdateMetadataTypeGroupRequest request, CancellationToken cancellationToken)
    {
        var hasMetadataTypeGroupSpecification = new GetMetadataTypeGroupsByIdSpecification(request.MetadataTypeGroupId);
        var metadataTypeGroup = metadataTypeGroupRepository.Get(hasMetadataTypeGroupSpecification);

        if (metadataTypeGroup == null)
        {
            throw new MetadataTypeGroupNotFoundException(ErrorMessages.MetadataTypeGroupNotFound);
        }

        metadataTypeGroup.Update(request.Name);
        await metadataTypeGroupRepository.SaveAsync(cancellationToken);
    }
}