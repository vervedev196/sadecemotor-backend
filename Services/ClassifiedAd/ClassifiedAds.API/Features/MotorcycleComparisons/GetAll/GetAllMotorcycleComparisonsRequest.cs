using MediatR;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Features.MotorcycleComparisons.GetAll;

public class GetAllMotorcycleComparisonsRequest(int pageIndex, int pageSize) : IRequest<PagedResponse<GetAllMotorcycleComparisonsResponse>>
{
    public int PageIndex { get; } = pageIndex >= 1 ? pageIndex : 1;
    public int PageSize { get; } = pageSize;
}