using FluentValidation;

namespace Notifications.API.Features.AccountNotification.GetAllByGrouping;

public class GetAllByGroupingNotificationsRequestValidator : AbstractValidator<GetAllByGroupingNotificationsRequest>
{
    public GetAllByGroupingNotificationsRequestValidator()
    {
        RuleFor(request => request.AccountId).NotEqual(Guid.Empty);
        RuleFor(request => request.PageIndex).GreaterThanOrEqualTo(1);
        RuleFor(request => request.PageSize).GreaterThanOrEqualTo(1).LessThanOrEqualTo(100);
    }
}