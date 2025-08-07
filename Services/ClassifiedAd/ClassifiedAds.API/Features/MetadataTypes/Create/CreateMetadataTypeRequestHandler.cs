using AutoMapper;
using ClassifiedAds.API.Constants;
using ClassifiedAds.Data.Relational.Entities;
using ClassifiedAds.Data.Relational.Interfaces;
using ClassifiedAds.API.Exceptions;
using ClassifiedAds.Data.Relational.Specifications.MetadataTypes;
using MediatR;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Features.MetadataTypes.Create;

public class CreateMetadataTypeRequestHandler(IMetadataTypeRepository metadataTypeRepository, IMapper mapper) : IRequestHandler<CreateMetadataTypeRequest, Response<CreateMetadataTypeResponse>>
{
    public async Task<Response<CreateMetadataTypeResponse>> Handle(CreateMetadataTypeRequest request, CancellationToken cancellationToken)
    {
        var metadataTypeSpecification = new GetMetadataTypeByNameSpecification(request.Name, request.CategoryId);
        var metadataType = metadataTypeRepository.Get(metadataTypeSpecification);
        
        if (metadataType != null)
        {
            throw new MetadataTypeNotFoundException(ErrorMessages.MetadataTypeAlreadyExists);
        }

        metadataType = new MetadataType(request.CategoryId, request.Name, request.Suffix);
        metadataTypeRepository.Add(metadataType);
        await metadataTypeRepository.SaveAsync(cancellationToken);

        var result = mapper.Map<CreateMetadataTypeResponse>(metadataType);
        var response = new Response<CreateMetadataTypeResponse>(result);

        return response;
    }
}