using FluentValidation;

namespace Notifications.API.Features.AccountNotification.Delete;

public class DeleteAccountNotificationRequestValidator : AbstractValidator<DeleteAccountNotificationRequest>
{
    public DeleteAccountNotificationRequestValidator()
    {
        RuleFor(x => x.NotificationId).NotEmpty();
        RuleFor(x => x.AccountId).NotEmpty();
    }
}