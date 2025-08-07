using AutoMapper;
using ClassifiedAds.API.Constants;
using ClassifiedAds.Data.Relational.Interfaces;
using ClassifiedAds.API.Exceptions;
using ClassifiedAds.Data.Relational.Specifications.MetadataTypes;
using ClassifiedAds.Data.Relational.Specifications.MetadataValues;
using MediatR;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Features.MetadataValues.GetById;

public class GetMetadataValueByIdRequestHandler(IMetadataTypeRepository metadataTypeRepository, IMetadataValueRepository metadataValueRepository, IMapper mapper)
    : IRequestHandler<GetMetadataValueByIdRequest, Response<GetMetadataValueByIdResponse>>
{
    public Task<Response<GetMetadataValueByIdResponse>> Handle(GetMetadataValueByIdRequest request, CancellationToken cancellationToken)
    {
        var metadataTypeSpecification = new GetMetadataTypeByIdSpecification(request.MetadataValueId);
        var metadataType = metadataTypeRepository.Get(metadataTypeSpecification);

        if (metadataType == null)
        {
            throw new MetadataTypeNotFoundException(ErrorMessages.MetadataTypeNotFound);
        }

        var metadataValuesSpecification = new GetMetadataValueByIdSpecification(request.MetadataValueId);
        var metadataValues = metadataValueRepository.Get(metadataValuesSpecification);

        var result = mapper.Map<GetMetadataValueByIdResponse>(metadataValues);
        var response = new Response<GetMetadataValueByIdResponse>(result);

        return Task.FromResult(response);
    }
}