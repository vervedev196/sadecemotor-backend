using MediatR;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Features.MetadataTypeGroups.Search;

public class SearchMetadataTypeGroupRequest : IRequest<PagedResponse<SearchMetadataTypeGroupResponse>>
{
    public string? Name { get; set; }
    public int PageIndex { get; set; }
    public int PageSize { get; set; }
}