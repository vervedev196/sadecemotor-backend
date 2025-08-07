using FluentValidation;

namespace Notifications.API.Features.AccountNotificationPermission.GetByModule;

public class GetNotificationPermissionsRequestValidator : AbstractValidator<GetNotificationPermissionsRequest>
{
    public GetNotificationPermissionsRequestValidator()
    {
        RuleFor(request => request.AccountId).NotEqual(Guid.Empty);
    }
}