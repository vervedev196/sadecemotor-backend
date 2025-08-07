using AutoMapper;
using Notifications.Data.Relational.Interfaces;
using MediatR;
using Notifications.Data.Relational.Specifications.AccountNotificationsPermissions;
using Notifications.Data.Relational.Specifications.Notifications;
using SadeceMotor.Shared.Models;

namespace Notifications.API.Features.AccountNotificationPermission.GetByModule;

public class GetNotificationPermissionsRequestHandler(IAccountNotificationPermissionRepository accountNotificationPermissionRepository,
    INotificationRepository notificationRepository,
    IMapper mapper) : IRequestHandler<GetNotificationPermissionsRequest, Response<List<GetNotificationPermissionsResponse>>>
{
    public Task<Response<List<GetNotificationPermissionsResponse>>> Handle(GetNotificationPermissionsRequest request, CancellationToken cancellationToken)
    {
        var accountNotificationsSpecification = new GetAccountNotificationPermissionByAccountIdSpecification(request.AccountId, request.ModuleType, "Notification.NotificationCategory");
        var accountNotifications = accountNotificationPermissionRepository.GetAll(accountNotificationsSpecification);
        
        var groupData = accountNotifications.GroupBy(x => x.Notification.NotificationCategory).OrderBy(o => o.Key.Order);
        
        var result = groupData.Select(x => new GetNotificationPermissionsResponse
        {
            CategoryName = x.Key.Name,
            Permissions = x.Select(y => new GetNotificationPermissionsResponsePermission
            {
                Id = y.AccountNotificationPermissionId,
                Name = y.Notification.Name,
                Email = y.Email,
                Mobile = y.Mobile
            }).OrderBy(o => o.Name).ToList()
        }).ToList();
        var response = new Response<List<GetNotificationPermissionsResponse>>(result);
        return Task.FromResult(response);
    }
}