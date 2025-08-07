using AutoMapper;
using ClassifiedAds.API.Constants;
using ClassifiedAds.Data.Relational.Interfaces;
using ClassifiedAds.API.Exceptions;
using ClassifiedAds.Data.Relational.Specifications.MetadataTypes;
using ClassifiedAds.Data.Relational.Specifications.MetadataValues;
using MediatR;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Features.MetadataValues.Search;

public class SearchMetadataValueRequestHandler(IMetadataTypeRepository metadataTypeRepository, IMetadataValueRepository metadataValueRepository, IMapper mapper)
    : IRequestHandler<SearchMetadataValueRequest, PagedResponse<SearchMetadataValueResponse>>
{
    public Task<PagedResponse<SearchMetadataValueResponse>> Handle(SearchMetadataValueRequest request, CancellationToken cancellationToken)
    {
        var metadataTypeSpecification = new GetMetadataTypeByIdSpecification(request.MetadataTypeId);
        var metadataType = metadataTypeRepository.Get(metadataTypeSpecification);

        if (metadataType == null)
        {
            throw new MetadataTypeNotFoundException(ErrorMessages.MetadataTypeNotFound);
        }

        var metadataValuesSpecification = new SearchMetadataValueSpecification(request.MetadataTypeId, request.Value, request.PageIndex - 1, request.PageSize);
        var metadataValues = metadataValueRepository.GetAll(metadataValuesSpecification);
        var count = metadataValueRepository.Count(metadataValuesSpecification);
        
        var result = mapper.Map<List<SearchMetadataValueResponse>>(metadataValues);
        var response = new PagedResponse<SearchMetadataValueResponse>(result, count, request.PageIndex, request.PageSize);

        return Task.FromResult(response);
    }
}