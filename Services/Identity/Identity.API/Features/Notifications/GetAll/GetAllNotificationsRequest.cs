using MediatR;
using SadeceMotor.Shared.Models;

namespace Identity.API.Features.Notifications.GetAll;

public class GetAllNotificationsRequest(int pageIndex = 1, int pageSize = 10) : IRequest<PagedResponse<GetAllNotificationsResponse>>
{
    public int PageIndex { get; } = pageIndex;
    public int PageSize { get; } = pageSize;
}