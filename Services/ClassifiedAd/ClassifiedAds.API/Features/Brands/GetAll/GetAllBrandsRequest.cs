using MediatR;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Features.Brands.GetAll;

public class GetAllBrandsRequest(string term, int pageIndex, int pageSize) : IRequest<PagedResponse<GetAllBrandsResponse>>
{
    public string SearchTerm { get; } = term;
    public int PageIndex { get; } = pageIndex >= 0 ? pageIndex : 1;
    public int PageSize { get; } = pageSize;
}