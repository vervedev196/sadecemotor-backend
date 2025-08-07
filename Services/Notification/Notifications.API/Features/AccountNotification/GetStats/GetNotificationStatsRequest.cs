using MediatR;
using Notifications.Data.Relational.Enums;

namespace Notifications.API.Features.AccountNotification.GetStats;

public class GetNotificationStatsRequest(NotificationModuleType moduleType, Guid accountId) : IRequest<GetNotificationStatsResponse>
{
    public NotificationModuleType ModuleType { get; set; } = moduleType;
    public Guid AccountId { get; set; } = accountId;
}