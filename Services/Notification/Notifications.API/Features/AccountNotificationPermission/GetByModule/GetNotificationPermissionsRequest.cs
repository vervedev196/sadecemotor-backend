using MediatR;
using Notifications.Data.Relational.Enums;
using SadeceMotor.Shared.Models;

namespace Notifications.API.Features.AccountNotificationPermission.GetByModule;

public class GetNotificationPermissionsRequest(Guid accountId, NotificationModuleType moduleType) : IRequest<Response<List<GetNotificationPermissionsResponse>>>
{
    public Guid AccountId { get; } = accountId;
    public NotificationModuleType ModuleType { get; } = moduleType;
}