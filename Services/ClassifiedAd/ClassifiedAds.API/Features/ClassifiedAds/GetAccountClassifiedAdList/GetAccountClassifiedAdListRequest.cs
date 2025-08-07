using MediatR;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Features.ClassifiedAds.GetAccountClassifiedAdList;

public class GetAccountClassifiedAdListRequest() : IRequest<PagedResponse<GetAccountClassifiedAdListResponse>>
{
    internal Guid AccountId { get; set; }
    public int PageIndex { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}