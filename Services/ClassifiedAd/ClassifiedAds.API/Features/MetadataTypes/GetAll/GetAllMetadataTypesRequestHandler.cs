using AutoMapper;
using ClassifiedAds.API.Constants;
using ClassifiedAds.Data.Relational.Interfaces;
using ClassifiedAds.API.Exceptions;
using ClassifiedAds.Data.Relational.Specifications.MetadataTypes;
using ClassifiedAds.Data.Relational.Specifications.MetadataValues;
using MediatR;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Features.MetadataTypes.GetAll;

public class GetAllMetadataTypesRequestHandler(IMetadataTypeRepository metadataTypeRepository, IMapper mapper) : IRequestHandler<GetAllMetadataTypesRequest, PagedResponse<GetAllMetadataTypesResponse>>
{
    public Task<PagedResponse<GetAllMetadataTypesResponse>> Handle(GetAllMetadataTypesRequest request, CancellationToken cancellationToken)
    {
        var metadataTypesSpecification = new GetAllMetadataTypesSpecification(request.CategoryId, request.SearchTerm, request.PageIndex - 1, request.PageSize, "Category", "MetadataValues", "MetadataTypeGroup");
        var metadataTypes = metadataTypeRepository.GetAll(metadataTypesSpecification);
        var count = metadataTypeRepository.Count(metadataTypesSpecification);
        
        if (metadataTypes == null)
        {
            throw new MetadataNotFoundException(ErrorMessages.MetadataTypeNotFound);
        }
        
        var result = mapper.Map<List<GetAllMetadataTypesResponse>>(metadataTypes);

        var response = new PagedResponse<GetAllMetadataTypesResponse>(result, count, request.PageIndex, request.PageSize);
        
        return Task.FromResult(response);
    }
}