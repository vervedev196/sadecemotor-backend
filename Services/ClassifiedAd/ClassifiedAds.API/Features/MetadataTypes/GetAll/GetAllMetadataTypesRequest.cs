using MediatR;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Features.MetadataTypes.GetAll;

public class GetAllMetadataTypesRequest : IRequest<PagedResponse<GetAllMetadataTypesResponse>>
{
    public Guid? CategoryId { get; set; }
    public string SearchTerm { get; set; }
    public int PageIndex { get; set; }
    public int PageSize { get; set; }
}