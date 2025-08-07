using FluentValidation;

namespace ClassifiedAds.API.Features.ClassifiedAds.ChangeStatus;

public class ChangeClassifiedAdStatusRequestValidator : AbstractValidator<ChangeClassifiedAdStatusRequest>
{
    public ChangeClassifiedAdStatusRequestValidator()
    {
        RuleFor(request => request.Id).NotEqual(Guid.Empty);
        RuleFor(request => request.Status).IsInEnum();
    }
}