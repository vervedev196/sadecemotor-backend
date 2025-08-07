using FluentValidation;

namespace ClassifiedAds.API.Features.ClassifiedAds.MarkAsPassive;

public class MarkAsPassiveRequestValidator : AbstractValidator<MarkAsPassiveRequest>
{
    public MarkAsPassiveRequestValidator()
    {
        RuleFor(request => request.ClassifiedAdNumber).GreaterThanOrEqualTo(1000000000);
    }
}