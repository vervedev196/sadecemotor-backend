using FluentValidation;

namespace Notifications.API.Features.ClassifiedAdNotificationSettings.GetByClassifiedAd;

public class GetByClassifiedAdRequestValidator : AbstractValidator<GetByClassifiedAdRequest>
{
    public GetByClassifiedAdRequestValidator()
    {
        RuleFor(x => x.ClassifiedAdId).NotEmpty();
        RuleFor(x => x.AccountId).NotEmpty();
    }
}