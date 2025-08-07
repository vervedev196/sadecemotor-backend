using FluentValidation;

namespace Notifications.API.Features.AccountNotificationPermission.UpdatePermission;

public class UpdateNotificationPermissionRequestValidator : AbstractValidator<UpdateNotificationPermissionRequest>
{
    public UpdateNotificationPermissionRequestValidator()
    {
        RuleFor(x => x.AccountId).NotEmpty();
        RuleFor(x => x.AccountNotificationPermissionId).NotEmpty();
        RuleFor(x => x.Email).NotNull();
        RuleFor(x => x.MobilePush).NotNull();
    }
}