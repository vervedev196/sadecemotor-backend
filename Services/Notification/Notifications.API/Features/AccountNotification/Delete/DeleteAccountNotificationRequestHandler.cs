using MediatR;
using Notifications.API.Constants;
using Notifications.API.Exceptions;
using Notifications.Data.Relational.Interfaces;
using Notifications.Data.Relational.Specifications.AccountNotifications;

namespace Notifications.API.Features.AccountNotification.Delete;

public class DeleteAccountNotificationRequestHandler(IAccountNotificationRepository accountNotificationRepository) : IRequestHandler<DeleteAccountNotificationRequest>
{
    public async Task Handle(DeleteAccountNotificationRequest request, CancellationToken cancellationToken)
    {
        var accountNotificationSpecification = new GetAccountNotificationByIdSpecification(request.AccountId, request.NotificationId);
        var accountNotification = accountNotificationRepository.GetAll(accountNotificationSpecification);
        
        if (accountNotification is null)
        {
            throw new AccountNotificationNotFoundException(ErrorMessages.AccountNotificationNotFound);
        }
        
        accountNotificationRepository.RemoveRange(accountNotification);
        await accountNotificationRepository.SaveAsync(cancellationToken);
    }
}