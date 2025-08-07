using FluentValidation;

namespace Notifications.API.Features.CommunityNotificationSettings.GetById;

public class GetCommunityNotificationSettingRequestValidator : AbstractValidator<GetCommunityNotificationSettingRequest>
{
    public GetCommunityNotificationSettingRequestValidator()
    {
        RuleFor(request => request.AccountId).NotEqual(Guid.Empty);
        RuleFor(request => request.CommunityId).NotEqual(Guid.Empty);
    }
}