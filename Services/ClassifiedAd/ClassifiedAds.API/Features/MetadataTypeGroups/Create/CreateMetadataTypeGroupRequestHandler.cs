using AutoMapper;
using ClassifiedAds.API.Constants;
using ClassifiedAds.API.Exceptions;
using ClassifiedAds.Data.Relational.Entities;
using ClassifiedAds.Data.Relational.Interfaces;
using ClassifiedAds.Data.Relational.Specifications.MetadataTypeGroups;
using MediatR;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Features.MetadataTypeGroups.Create;

public class CreateMetadataTypeGroupRequestHandler(
    IMetadataTypeGroupRepository metadataTypeGroupRepository,
    IMapper mapper) : IRequestHandler<CreateMetadataTypeGroupRequest, Response<CreateMetadataTypeGroupResponse>>
{
    public async Task<Response<CreateMetadataTypeGroupResponse>> Handle(CreateMetadataTypeGroupRequest request,
        CancellationToken cancellationToken)
    {
        var metadataTypeGroupSpecification = new GetMetadataTypeGroupsByNameSpecification(request.Name);
        var isExistMetadataTypeGroup = metadataTypeGroupRepository.Any(metadataTypeGroupSpecification);

        if (isExistMetadataTypeGroup)
            throw new MetadataTypeGroupAlreadyExistsException(ErrorMessages.MetadataTypeGroupAlreadyExists);
        
        var metadataTypeGroup = new MetadataTypeGroup(request.Name, 0, request.CreatedBy);
        metadataTypeGroupRepository.Add(metadataTypeGroup);
        await metadataTypeGroupRepository.SaveAsync(cancellationToken);

        var result = mapper.Map<CreateMetadataTypeGroupResponse>(metadataTypeGroup);
        var response = new Response<CreateMetadataTypeGroupResponse>(result);

        return response;
    }
}