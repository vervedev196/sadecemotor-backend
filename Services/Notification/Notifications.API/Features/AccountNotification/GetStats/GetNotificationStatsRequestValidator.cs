using FluentValidation;

namespace Notifications.API.Features.AccountNotification.GetStats;

public class GetNotificationStatsRequestValidator : AbstractValidator<GetNotificationStatsRequest>
{
    public GetNotificationStatsRequestValidator()
    {
        RuleFor(x => x.ModuleType).IsInEnum();
        RuleFor(x => x.AccountId).NotEmpty();
    }
}