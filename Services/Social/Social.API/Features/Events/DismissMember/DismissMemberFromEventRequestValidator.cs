using FluentValidation;

namespace Social.API.Features.Events.DismissMember;

public class DismissMemberFromEventRequestValidator : AbstractValidator<DismissMemberFromEventRequest>
{
    public DismissMemberFromEventRequestValidator()
    {
        RuleFor(request => request.AccountId).NotEqual(Guid.Empty);
        RuleFor(request => request.RequestedAccountId).NotEqual(Guid.Empty);
    }
}