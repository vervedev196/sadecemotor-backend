using FluentValidation;

namespace Identity.API.Features.Notifications.Permissions;

public class GetAllNotificationPermissionsRequestValidator : AbstractValidator<GetAllNotificationPermissionsRequest>
{
    public GetAllNotificationPermissionsRequestValidator()
    {
        RuleFor(request => request.AccountId).NotEqual(Guid.Empty);
    }
}