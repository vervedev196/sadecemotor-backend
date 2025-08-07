using MediatR;
using Notifications.API.Constants;
using Notifications.API.Exceptions;
using Notifications.Data.Relational.Interfaces;
using Notifications.Data.Relational.Specifications.AccountNotificationsPermissions;

namespace Notifications.API.Features.AccountNotificationPermission.UpdatePermission;

public class UpdateNotificationPermissionRequestHandler(
    IAccountNotificationPermissionRepository accountNotificationPermissionRepository)
    : IRequestHandler<UpdateNotificationPermissionRequest>
{
    public async Task Handle(UpdateNotificationPermissionRequest request, CancellationToken cancellationToken)
    {
        var permissionSpecification = new GetAccountNotificationPermissionByIdSpecification(request.AccountNotificationPermissionId);
        var accountNotificationPermission = accountNotificationPermissionRepository.Get(permissionSpecification);

        if (accountNotificationPermission == null)
        {
            throw new AccountPermissionNotFoundException(ErrorMessages.AccountPermissionNotFound);
        }

        accountNotificationPermission.Update(request.Email, request.MobilePush, request.ModifiedBy ?? "system");
        accountNotificationPermissionRepository.Update(accountNotificationPermission);
        await accountNotificationPermissionRepository.SaveAsync(cancellationToken);
    }
}