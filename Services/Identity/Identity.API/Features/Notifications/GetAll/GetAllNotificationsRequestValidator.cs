using FluentValidation;

namespace Identity.API.Features.Notifications.GetAll;

public class GetAllNotificationsRequestValidator : AbstractValidator<GetAllNotificationsRequest>
{
    public GetAllNotificationsRequestValidator()
    {
        RuleFor(request => request.PageIndex).GreaterThanOrEqualTo(1);
        RuleFor(request => request.PageSize).GreaterThanOrEqualTo(1).LessThanOrEqualTo(100);
    }
}