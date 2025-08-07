using MediatR;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Features.ClassifiedAdComplaints.GetByClassifiedAdId;

public class GetClassifiedAdComplatinsByClassifiedAdIdRequest(Guid classifiedAdId, int pageIndex, int pageSize) : IRequest<PagedResponse<GetClassifiedAdComplatinsByClassifiedAdIdResponse>>
{
    public Guid ClassifiedAdId { get; set; } = classifiedAdId;
    public int PageIndex { get; set; } = pageIndex;
    public int PageSize { get; set; } = pageSize;
}