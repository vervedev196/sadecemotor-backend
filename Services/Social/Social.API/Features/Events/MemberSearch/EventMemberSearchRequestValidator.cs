using FluentValidation;

namespace Social.API.Features.Events.MemberSearch;

public class EventMemberSearchRequestValidator : AbstractValidator<EventMemberSearchRequest>
{
    public EventMemberSearchRequestValidator()
    {
        RuleFor(request => request.EventId).NotEqual(Guid.Empty);
        RuleFor(request => request.Keyword).NotEmpty();
    }
}