using MediatR;
using Notifications.Data.Relational.Enums;
using SadeceMotor.Shared.Models;

namespace Notifications.API.Features.AccountNotification.GetAllByGrouping;

public class GetAllByGroupingNotificationsRequest(Guid accountId, NotificationModuleType moduleType, int pageIndex = 1, int pageSize = 10) : IRequest<PagedResponse<GetAllByGroupingNotificationsResponse>>
{
    public Guid AccountId { get; } = accountId;
    public NotificationModuleType ModuleType { get; } = moduleType;
    public int PageIndex { get; } = pageIndex;
    public int PageSize { get; } = pageSize;
}