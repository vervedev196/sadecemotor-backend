using AutoMapper;
using ClassifiedAds.Data.Relational.Interfaces;
using ClassifiedAds.Data.Relational.ValueObjects;
using ClassifiedAds.Data.Relational.Specifications.MetadataForms;
using ClassifiedAds.Data.Relational.Specifications.MetadataValues;
using MediatR;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Features.MetadataForms.Search;

public class SearchMetadataFormsRequestHandler(IMetadataFormRepository metadataFormRepository, IMapper mapper) : IRequestHandler<SearchMetadataFormsRequest, PagedResponse<SearchMetadataFormsResponse>>
{
    public Task<PagedResponse<SearchMetadataFormsResponse>> Handle(SearchMetadataFormsRequest request, CancellationToken cancellationToken)
    {
        var metadataFormsSpecification = new SearchMetadataFormsSpecification(request.CategoryId, request.MetadataTypeId, request.FormType, request.PageIndex - 1, request.PageSize, "MetadataType", "Category");
        var metadataForms = metadataFormRepository.GetAll(metadataFormsSpecification);
        var count = metadataFormRepository.Count(metadataFormsSpecification);
        
        var result = mapper.Map<List<SearchMetadataFormsResponse>>(metadataForms);
        var response = new PagedResponse<SearchMetadataFormsResponse>(result, count, request.PageIndex, request.PageSize);
        
        return Task.FromResult(response);
    }
}