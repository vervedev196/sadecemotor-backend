using FluentValidation;

namespace Social.API.Features.Events.CmsClose;

public class CmsCloseEventRequestValidator : AbstractValidator<CmsCloseEventRequest>
{
    public CmsCloseEventRequestValidator()
    {
        RuleFor(x => x.EventId).NotEqual(Guid.Empty);
    }
}