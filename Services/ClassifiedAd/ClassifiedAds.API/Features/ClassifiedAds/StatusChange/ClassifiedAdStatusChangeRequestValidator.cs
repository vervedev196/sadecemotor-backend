using FluentValidation;

namespace ClassifiedAds.API.Features.ClassifiedAds.StatusChange;

public class ClassifiedAdStatusChangeRequestValidator : AbstractValidator<ClassifiedAdStatusChangeRequest>
{
    public ClassifiedAdStatusChangeRequestValidator()
    {
        RuleFor(request => request.ClassifiedAdId).NotEqual(Guid.Empty);
        RuleFor(request => request.Status).IsInEnum();
    }
}