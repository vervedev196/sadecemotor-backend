using FluentValidation;

namespace Notifications.API.Features.AccountNotificationPermission.UpdateAllPermission;

public class UpdateAllNotificationPermissionRequestValidator : AbstractValidator<UpdateAllNotificationPermissionRequest>
{
    public UpdateAllNotificationPermissionRequestValidator()
    {
        RuleFor(x => x.AccountId).NotEmpty();
        RuleFor(x => x.Email).NotNull();
        RuleFor(x => x.MobilePush).NotNull();
    }
}