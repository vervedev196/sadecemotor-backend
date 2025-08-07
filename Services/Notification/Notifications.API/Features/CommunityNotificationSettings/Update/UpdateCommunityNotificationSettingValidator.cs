using FluentValidation;

namespace Notifications.API.Features.CommunityNotificationSettings.Update;

public class UpdateCommunityNotificationSettingValidator : AbstractValidator<UpdateCommunityNotificationSettingRequest>
{
    public UpdateCommunityNotificationSettingValidator()
    {
        RuleFor(request => request.AccountId).NotEqual(Guid.Empty);
        RuleFor(request => request.CommunityId).NotEqual(Guid.Empty);
        RuleFor(request => request.EmailNotification).NotNull();
        RuleFor(request => request.PushNotification).NotNull();
        RuleFor(request => request.NotificationType).IsInEnum();
    }
}