using AutoMapper;
using Identity.Data.Relational.Interfaces;
using Identity.Data.Relational.Specifications.AccountNotifications;
using MediatR;
using SadeceMotor.Shared.Models;

namespace Identity.API.Features.Notifications.Permissions;

public class GetAllNotificationPermissionsRequestHandler(IAccountNotificationPermissionRepository accountNotificationPermissionRepository, IMapper mapper) : IRequestHandler<GetAllNotificationPermissionsRequest, Response<List<GetAllNotificationPermissionsResponse>>>
{
    public Task<Response<List<GetAllNotificationPermissionsResponse>>> Handle(GetAllNotificationPermissionsRequest request, CancellationToken cancellationToken)
    {
        var accountNotificationsSpecification = new GetAccountNotificationByAccountIdSpecification(request.AccountId, "NotificationPermission.NotificationCategory");
        var accountNotifications = accountNotificationPermissionRepository.GetAll(accountNotificationsSpecification);

        var result = mapper.Map<List<GetAllNotificationPermissionsResponse>>(accountNotifications);
        var response = new Response<List<GetAllNotificationPermissionsResponse>>(result);
        return Task.FromResult(response);
    }
}