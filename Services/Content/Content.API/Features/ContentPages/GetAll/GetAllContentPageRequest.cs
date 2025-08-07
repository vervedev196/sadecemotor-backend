using MediatR;
using SadeceMotor.Shared.Models;

namespace Content.API.Features.ContentPages.GetAll;

public class GetAllContentPageRequest(int pageIndex, int pageSize) : IRequest<PagedResponse<GetAllContentPageResponse>>
{
    public int PageIndex { get; set; } = pageIndex;
    public int PageSize { get; set; } = pageSize;
}