using AutoMapper;
using ClassifiedAds.API.Constants;
using ClassifiedAds.Data.Relational.Interfaces;
using ClassifiedAds.API.Exceptions;
using ClassifiedAds.Data.Relational.Specifications.MetadataTypes;
using ClassifiedAds.Data.Relational.Specifications.MetadataValues;
using MediatR;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Features.MetadataValues.GetByMetadataTypeId;

public class GetMetadataValueByMetadataTypeIdRequestHandler(IMetadataTypeRepository metadataTypeRepository, IMetadataValueRepository metadataValueRepository, IMapper mapper)
    : IRequestHandler<GetMetadataValueByMetadataTypeIdRequest, Response<List<GetMetadataValueByMetadataTypeIdResponse>>>
{
    public Task<Response<List<GetMetadataValueByMetadataTypeIdResponse>>> Handle(GetMetadataValueByMetadataTypeIdRequest request, CancellationToken cancellationToken)
    {
        var metadataTypeSpecification = new GetMetadataTypeByIdSpecification(request.MetadataTypeId);
        var metadataType = metadataTypeRepository.Get(metadataTypeSpecification);

        if (metadataType == null)
        {
            throw new MetadataTypeNotFoundException(ErrorMessages.MetadataTypeNotFound);
        }

        var metadataValuesSpecification = new GetMetadataValueByMetadataTypeIdSpecification(request.MetadataTypeId);
        var metadataValues = metadataValueRepository.GetAll(metadataValuesSpecification);

        var result = mapper.Map<List<GetMetadataValueByMetadataTypeIdResponse>>(metadataValues);
        var response = new Response<List<GetMetadataValueByMetadataTypeIdResponse>>(result);

        return Task.FromResult(response);
    }
}