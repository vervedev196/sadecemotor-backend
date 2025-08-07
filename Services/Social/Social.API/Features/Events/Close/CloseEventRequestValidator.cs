using FluentValidation;

namespace Social.API.Features.Events.Close;

public class CloseEventRequestValidator : AbstractValidator<CloseEventRequest>
{
    public CloseEventRequestValidator()
    {
        RuleFor(x => x.EventId).NotEqual(Guid.Empty);
        RuleFor(x => x.AccountId).NotEqual(Guid.Empty);
    }
}