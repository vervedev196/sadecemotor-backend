using MediatR;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Features.ClassifiedAdAcceleratePackages.GetByAccountId;

public class GetAcceleratePackagesByAccountIdRequest(Guid accountId, int pageIndex, int pageSize) : IRequest<PagedResponse<GetAcceleratePackagesByAccountIdResponse>>
{
    public int PageIndex { get; } = pageIndex;
    public int PageSize { get; } = pageSize;
    public Guid AccountId { get; set; } = accountId;
}