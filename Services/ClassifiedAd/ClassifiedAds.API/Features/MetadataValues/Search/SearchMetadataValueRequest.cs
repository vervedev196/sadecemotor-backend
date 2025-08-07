using MediatR;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Features.MetadataValues.Search;

public class SearchMetadataValueRequest : IRequest<PagedResponse<SearchMetadataValueResponse>>
{
    public Guid MetadataTypeId { get; set; }
    public string? Value { get; set; }
    public int PageIndex { get; set; }
    public int PageSize { get; set; }
}