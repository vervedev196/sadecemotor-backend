using MediatR;
using Notifications.API.Constants;
using Notifications.API.Exceptions;
using Notifications.Data.Relational.Interfaces;
using Notifications.Data.Relational.Specifications.AccountNotificationsPermissions;

namespace Notifications.API.Features.AccountNotificationPermission.UpdateAllPermission;

public class UpdateAllNotificationPermissionRequestHandler(
    IAccountNotificationPermissionRepository accountNotificationPermissionRepository)
    : IRequestHandler<UpdateAllNotificationPermissionRequest>
{
    public async Task Handle(UpdateAllNotificationPermissionRequest request, CancellationToken cancellationToken)
    {
        var permissionSpecification = new GetAccountNotificationPermissionByAccountIdSpecification(request.AccountId);
        var accountNotificationPermission = accountNotificationPermissionRepository.GetAll(permissionSpecification).ToList();

        if (accountNotificationPermission == null || accountNotificationPermission.Count == 0)
        {
            throw new AccountPermissionNotFoundException(ErrorMessages.AccountPermissionNotFound);
        }

        accountNotificationPermission.ForEach(x =>
        {
            x.Update(request.Email, request.MobilePush, request.ModifiedBy ?? "system");
            accountNotificationPermissionRepository.Update(x);
        });
        await accountNotificationPermissionRepository.SaveAsync(cancellationToken);
    }
}