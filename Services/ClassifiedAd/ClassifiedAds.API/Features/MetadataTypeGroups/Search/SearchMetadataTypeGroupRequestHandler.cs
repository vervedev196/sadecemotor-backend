using AutoMapper;
using ClassifiedAds.Data.Relational.Interfaces;
using ClassifiedAds.Data.Relational.Specifications.MetadataTypeGroups;
using MediatR;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Features.MetadataTypeGroups.Search;

public class SearchMetadataTypeGroupRequestHandler(
    IMetadataTypeGroupRepository metadataTypeGroupRepository,
    IMapper mapper)
    : IRequestHandler<SearchMetadataTypeGroupRequest, PagedResponse<SearchMetadataTypeGroupResponse>>
{
    public Task<PagedResponse<SearchMetadataTypeGroupResponse>> Handle(SearchMetadataTypeGroupRequest request,
        CancellationToken cancellationToken)
    {
        var metadataTypeGroupSpecification =
            new SearchMetadataTypeGroupsSpecification(request.Name, request.PageIndex - 1, request.PageSize);
        var metadataTypeGroups = metadataTypeGroupRepository.GetAll(metadataTypeGroupSpecification);
        var count = metadataTypeGroupRepository.Count(metadataTypeGroupSpecification);

        var result = mapper.Map<List<SearchMetadataTypeGroupResponse>>(metadataTypeGroups);
        var response =
            new PagedResponse<SearchMetadataTypeGroupResponse>(result, count, request.PageIndex, request.PageSize);

        return Task.FromResult(response);
    }
}