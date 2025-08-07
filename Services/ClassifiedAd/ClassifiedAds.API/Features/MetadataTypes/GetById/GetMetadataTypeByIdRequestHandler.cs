using AutoMapper;
using ClassifiedAds.API.Constants;
using ClassifiedAds.Data.Relational.Interfaces;
using ClassifiedAds.API.Exceptions;
using ClassifiedAds.Data.Relational.Specifications.MetadataTypes;
using MediatR;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Features.MetadataTypes.GetById;

public class GetMetadataTypeByIdRequestHandler(IMetadataTypeRepository metadataTypeRepository, IMapper mapper) : IRequestHandler<GetMetadataTypeByIdRequest, Response<GetMetadataTypeByIdResponse>>
{
    public Task<Response<GetMetadataTypeByIdResponse>> Handle(GetMetadataTypeByIdRequest request, CancellationToken cancellationToken)
    {
        var metadataTypeSpecification = new GetMetadataTypeByIdSpecification(request.MetadataTypeId, "MetadataValues");
        var metadataType = metadataTypeRepository.Get(metadataTypeSpecification);

        if (metadataType == null)
        {
            throw new MetadataNotFoundException(ErrorMessages.MetadataTypeNotFound);
        }

        var result = mapper.Map<GetMetadataTypeByIdResponse>(metadataType);
        var response = new Response<GetMetadataTypeByIdResponse>(result);
        
        return Task.FromResult(response);
    }
}