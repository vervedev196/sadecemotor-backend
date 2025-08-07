using FluentValidation;

namespace Notifications.API.Features.ClassifiedAdNotificationSettings.Update;

public class UpdateClassifiedAdNotificationSettingValidator : AbstractValidator<UpdateClassifiedAdNotificationSettingRequest>
{
    public UpdateClassifiedAdNotificationSettingValidator()
    {
        RuleFor(x => x.AccountId).NotEmpty();
        RuleFor(x => x.ClassifiedAdId).NotEmpty();
        RuleFor(x => x.PriceLimit).NotNull().When(x => x.HasPriceLimit);
    }
}